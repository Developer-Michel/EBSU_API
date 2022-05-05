using System.Diagnostics;
using EBSU_API.Services.SapDocServices.DocLinesServices.Interface;
using EBSU_API.Services.SapDocServices.Interface;
using EBSUStandardLibrary.MDL.FloorFeedBack;
using EBSUStandardLibrary.MDL.ProductionOrderEntities;
using EBSUStandardLibrary.MDL.SapModel;
using EBSUStandardLibrary.MDL.SapModel.ResourceHierarchy;
using EBSUStandardLibrary.Models;
using EBSUStandardLibrary.Services.SapDocServices;
using EBSUStandardLibrary.Services.SapDocServices.Interface;
using EBSUStandardLibrary.Services.SapDocServices.SapDocLinesServices;
using EBSUStandardLibrary.Utilities.Converter;
using EBSUStandardLibrary.Utilities.ExceptionError;
using EBSUStandardLibrary.Utilities.Validator;
using SAPbobsCOM;

namespace EBSU_API.Services.SapDocServices
{
    public class ProductionOrdersService : IProductionOrdersService

    {
        private readonly IProductionOrdersLineService _productionOrdersLineService;
        private IObinService _obinService;
        private IOwhsService _owhsService;
        private readonly IDocumentService _documentService;
        private readonly SapContext _context;
        private readonly IOittService _oittService;
        private readonly IOrcjService _orcjService;


        private const string getReleasedProductionOrders = "select DocEntry, DocNum, U_WorkOrderRef, ItemCode, PlannedQty, CmpltQty, Warehouse, StartDate, StageNames = JSON_VALUE(REPLACE((SELECT _ = line.Name FROM WOR4 line WHERE line.DocEntry = wo.DocEntry FOR JSON PATH),'\"},{\"_\":\"',','),'$[0]._') from OWOR wo"; //+ " where Status = 'R'"; Use on the release
        private const string getReleasedProductionOrdersWithWhsCode = "select DocEntry, DocNum, U_WorkOrderRef, ItemCode, PlannedQty, CmpltQty, Warehouse, StartDate, StageNames = JSON_VALUE(REPLACE((SELECT _ = line.Name FROM WOR4 line WHERE line.DocEntry = wo.DocEntry FOR JSON PATH),'\"},{\"_\":\"',','),'$[0]._') from OWOR wo where Warehouse = "; //+ " where Status = 'R'"; Use on the release


        public ProductionOrdersService(IDocumentService documentService, SapContext context, IProductionOrdersLineService productionOrdersLineService, IOittService oittService, IObinService obinService, IOwhsService owhsService, IOrcjService orcjService)
        {
            _documentService = documentService;
            _context = context;
            _productionOrdersLineService = productionOrdersLineService;
            _oittService = oittService;
            _obinService = obinService;
            _owhsService = owhsService;
            _orcjService = orcjService;
        }

        public ProductionOrders GetDoc(Company EBSU, int docEntry)
        {
            ProductionOrders po = (ProductionOrders)EBSU.GetBusinessObject(BoObjectTypes.oProductionOrders);
            po.GetByKey(docEntry);
            return po;
        }

        public List<ProductionOrder> GetReleasedProductionOrders(Company EBSU, string whsCode = "")
        {
            List<ProductionOrder> result = new List<ProductionOrder>();
            Recordset Rset = (Recordset)EBSU.GetBusinessObject(BoObjectTypes.BoRecordset);
            if (whsCode.Equals(""))
                Rset.DoQuery(getReleasedProductionOrders);
            else
                Rset.DoQuery(getReleasedProductionOrdersWithWhsCode + "'" + whsCode + "'");

            for (int i = 0; i < Rset.RecordCount; i++)
            {
                result.Add(new ProductionOrder(
                    docEntry: int.Parse(Rset.Fields.Item(0).Value.ToString()),
                    docNum: int.Parse(Rset.Fields.Item(1).Value.ToString()),
                    workOrderRef: Rset.Fields.Item(2).Value.ToString(),
                    itemCode: Rset.Fields.Item(3).Value.ToString(),
                    plannedQty: double.Parse(Rset.Fields.Item(4).Value.ToString()),
                    completedQty: double.Parse(Rset.Fields.Item(5).Value.ToString()),
                    whsCode: Rset.Fields.Item(6).Value.ToString(),
                    startDate: DateTime.Parse(Rset.Fields.Item(7).Value.ToString()),
                    stageNamesWithComma: Rset.Fields.Item(8).Value.ToString()
                ));
                Rset.MoveNext();
            }

            result.Sort();
            return result;
        }

        public void ChangeRoutingDocumentProductionOrder(Company EBSU, UpdateOworDto updateDoc,
            double? resourceConversionMult = null)
        {
            Dictionary<int, string> nameByStageId;
            Dictionary<string, List<ProductionOrdersLineModel>> ressourceByStageName; //ressource per stage of given routing
            string plantCode;
            string routingNum;

            Recordset recordset = (Recordset)EBSU.GetBusinessObject(BoObjectTypes.BoRecordset);
            ProductionOrders po = GetDoc(EBSU, updateDoc.DocEntry);
            po.Warehouse = updateDoc.WhsCode;
            plantCode = _owhsService.GetWhsAbrev(updateDoc.WhsCode);


            //////////////////////////////////////

            if (po.UserFields.Fields.Item("U_RoutingNum").Value == null || po.UserFields.Fields.Item("U_RoutingNum").Value.ToString().Length <= 0) //if routing num doesnt exist already init it for this owor
            {
                po.UserFields.Fields.Item("U_RoutingNum").Value = _oittService.GetRootingNum(po.ItemNo);
            }

            //////////////////////////////////////


            //find an existing routing related to the warehouse and item
            nameByStageId = _productionOrdersLineService.GetStageNameByStageId(po.Stages);
            routingNum = plantCode + "[" + po.UserFields.Fields.Item("U_RoutingNum").Value.ToString() + "]";
            ressourceByStageName = _productionOrdersLineService.GetResourceByStageOfRouting(EBSU, routingNum);
            ValidateRouting.Validate(nameByStageId, ressourceByStageName, updateDoc.DocEntry, updateDoc.WhsCode,
                routingNum);



            if (resourceConversionMult != null)
            {
                foreach (var key in ressourceByStageName.Keys)
                {
                    //List<ProductionOrdersLineModel> modifiedResources;
                    foreach (var productionOrderLineModel in ressourceByStageName[key])
                    {
                        productionOrderLineModel.BaseQty =
                            (double)(productionOrderLineModel.BaseQty * resourceConversionMult);
                    }
                    //ressourceByStageName[key] = ressourceByStageName[key].ForEach(x=>x.BaseQTY=x.BaseQTY*resourceConversionMult);
                }
            }


            ////////////////////////////////////////////////////

            //ProductionOrders_Lines line = Rset.Lines;
            IList<ProductionOrdersLineModel> lines = _productionOrdersLineService.DeleteAllLineOfOworAndSavingItems(po);

            PopulateOworWithGivenResourceAndItem(po, lines, ressourceByStageName, nameByStageId);

            po.UpdateAllocation = BoUpdateAllocationEnum.bouaRunCalculation;
            po.RoutingDateCalculation = ResourceAllocationEnum.raEndDateBackwards;
            SetUpStartDateFowardRoutingDate(EBSU, po, po.StartDate);
            Update(EBSU, po);

            _productionOrdersLineService.AffectChangesToStages(routingNum, po);


        }

        //generate a work order without using a ORDR as a doc father mostly use for nesting right now
        public int GenerateWorkOrdersFromNothing(Company EBSU, ProductionOrdersModel doc)
        {
            ProductionOrders po = (ProductionOrders)EBSU.GetBusinessObject(BoObjectTypes.oProductionOrders);
            po.ItemNo = doc.ItemCode;
            po.DueDate = doc.EndDate;
            po.StartDate = doc.StartDate;
            if (doc.ReceiptBin != null)
                po.UserFields.Fields.Item("U_toBinCode").Value = doc.ReceiptBin;
            po.PlannedQuantity = doc.PlannedQty;
            po.ProductionOrderType = SAPbobsCOM.BoProductionOrderTypeEnum.bopotStandard;
            po.ProductionOrderOrigin = SAPbobsCOM.BoProductionOrderOriginEnum.bopooManual;
            po.UpdateAllocation = BoUpdateAllocationEnum.bouaRunCalculation;
            po.RoutingDateCalculation = ResourceAllocationEnum.raEndDateBackwards;
            if (doc.WorkOrderRef != null)
                po.UserFields.Fields.Item("U_WorkOrderRef").Value = doc.WorkOrderRef;
            if (doc.Father != null)
                po.UserFields.Fields.Item("U_fatherWOdocEntry").Value = doc.Father;
            po.UserFields.Fields.Item("U_RoutingNum").Value = _oittService.GetRootingNum(doc.ItemCode);
            return Add(EBSU, po);


        }

        //generate all workorder for all ORDR line 
        public void GenerateWorkOrdersFromOrdr(Company EBSU, int docEntry)
        {
            bool result = true;
            string resultMessage = "";
            List<string> existingItemCodes = new List<string>();
            Recordset recordset = (Recordset)EBSU.GetBusinessObject(BoObjectTypes.BoRecordset);

            ProductionOrders po = (ProductionOrders)EBSU.GetBusinessObject(BoObjectTypes.oProductionOrders);
            var so = (Documents)EBSU.GetBusinessObject(BoObjectTypes.oOrders);
            so.GetByKey(docEntry);
            recordset.DoQuery("Select ItemCode from OWOR where OriginAbs=" + docEntry);
            for (int i = 1; i <= recordset.RecordCount; i++)
            {

                Console.WriteLine(recordset.Fields.Item(0).Value.ToString());
                existingItemCodes.Add(recordset.Fields.Item(0).Value.ToString());
                recordset.MoveNext();

            }

            var poAddedCount = 0;
            for (int i = 0; i < so.Lines.Count; i++)
            {

                so.Lines.SetCurrentLine(i);





                if (existingItemCodes.Contains(so.Lines.ItemCode))
                {
                    continue;
                }

                po.ItemNo = so.Lines.ItemCode;
                po.StartDate = so.DocDate;
                po.DueDate = so.DocDueDate;
                po.PlannedQuantity = so.Lines.Quantity;
                po.CustomerCode = so.CardCode;
                po.ProductionOrderOriginEntry = so.DocEntry;
                po.ProductionOrderType = SAPbobsCOM.BoProductionOrderTypeEnum.bopotStandard;
                po.ProductionOrderOrigin = SAPbobsCOM.BoProductionOrderOriginEnum.bopooSalesOrder;
                po.UpdateAllocation = BoUpdateAllocationEnum.bouaRunCalculation;
                po.RoutingDateCalculation = ResourceAllocationEnum.raEndDateBackwards;
                po.UserFields.Fields.Item("U_WorkOrderRef").Value = $"{so.DocNum}.{so.Lines.LineNum}-1";
                po.UserFields.Fields.Item("U_RoutingNum").Value = _oittService.GetRootingNum(so.Lines.ItemCode);
                var newKey = Add(EBSU, po);


                so.Lines.UserFields.Fields.Item("U_Reference").Value = newKey;
                _documentService.Update(EBSU, so);
                poAddedCount++;



            }

            if (poAddedCount == 0)
                throw new Exception("No workOrderAdded");
        }

        public int Add(Company EBSU, ProductionOrders po)
        {

            if (po.Add() != 0)
                throw new FailedUpdateSapException(po.DocumentNumber.ToString() + " " + EBSU.GetLastErrorDescription());
            return int.Parse(EBSU.GetNewObjectKey());
        }

        public void Update(Company EBSU, ProductionOrders po)
        {

            if (po.Update() != 0)
                throw new FailedUpdateSapException(po.DocumentNumber.ToString() + " " + EBSU.GetLastErrorDescription());

        }

        public void UpdateStatusOwor(ProductionOrders po, string status) //C complete, R: release, L: canceled
        {
            po.ProductionOrderStatus = SAPBoObjectConverter.ToBoProductionOrderStatusEnum(status);
        }
        public List<StageDTO> GetExpectedNewRoutingProductionOrder(Company EBSU, int docEntry, DateTime date, char TypeOfRouting = 'S')
        {
            ProductionOrders productionOrderDoc = (ProductionOrders)EBSU.GetBusinessObject(BoObjectTypes.oProductionOrders);
            productionOrderDoc.GetByKey(docEntry);
            switch (TypeOfRouting)
            {
                case 'E':
                    productionOrderDoc.DueDate = date;
                    productionOrderDoc.UpdateAllocation = BoUpdateAllocationEnum.bouaRunCalculation;
                    productionOrderDoc.RoutingDateCalculation = ResourceAllocationEnum.raEndDateBackwards;
                    SetUpEndDateBackwardRoutingDate(EBSU, productionOrderDoc, date);
                    break;
                case 'S':
                    productionOrderDoc.StartDate = date;
                    productionOrderDoc.UpdateAllocation = BoUpdateAllocationEnum.bouaRunCalculation;
                    productionOrderDoc.RoutingDateCalculation = ResourceAllocationEnum.raStartDateForwards;
                    SetUpStartDateFowardRoutingDate(EBSU, productionOrderDoc, date);
                    break;
            }
            List<StageDTO> stages = new List<StageDTO>();


            for (int n = 0; n < productionOrderDoc.Stages.Count; n++)//delete
            {
                productionOrderDoc.Stages.SetCurrentLine(n);

                stages.Add(new StageDTO { StageName = productionOrderDoc.Stages.Name, StartDate = productionOrderDoc.Stages.StartDate, EndDate = productionOrderDoc.Stages.EndDate });

            }
            return stages;
        }

        public void AddReleaseQty(Company EBSU, AddProductionQtyDto doc)
        {
            ProductionOrders po = (ProductionOrders)EBSU.GetBusinessObject(BoObjectTypes.oProductionOrders);
            SAPbobsCOM.Documents ReceiptEXit =
                (SAPbobsCOM.Documents)(EBSU.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oInventoryGenExit));
            SAPbobsCOM.Documents ReceiptProd =
                (SAPbobsCOM.Documents)(EBSU.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oInventoryGenEntry));
            po.GetByKey(doc.DocEntry);
            _productionOrdersLineService.FindLineByItemCode(po, doc.ResCode, doc.StageId); //set the doc to the line of the resCode;

            if (_context.Wor1s
                    .FirstOrDefault(
                        x => x.ItemCode == doc.ResCode && x.StageId == doc.StageId &&
                             doc.DocEntry == x.DocEntry) //if resource is not started start it
                    ?.URowStatus != "I")
                UpdateResourceStatus(EBSU,
                    new ProductionOrdersLineModel()
                    { DocEntry = doc.DocEntry, ItemCode = doc.ResCode, StageId = doc.StageId, Status = "I" });
            var i = po.Lines.ItemNo;
            string flushType = po.Lines.UserFields.Fields.Item("U_BOMflush").Value.ToString();
            switch (flushType)
            {
                case "R": //resource
                    _productionOrdersLineService.AddReleaseQtyToResourceLinesReceipt(po, ReceiptEXit, doc.Quantity);
                    _documentService.Add(EBSU, ReceiptEXit);
                    return;
                case "S": //stage
                    _productionOrdersLineService.AddReleaseQtyToResourceLinesReceipt(po, ReceiptEXit, doc.Quantity);
                    _productionOrdersLineService.BackFlushItemsOfStage(EBSU, po, ReceiptEXit, doc.Quantity);
                    _documentService.Add(EBSU, ReceiptEXit);
                    return;
                case "W": //workorder
                    _productionOrdersLineService.AddReleaseQtyToResourceLinesReceipt(po, ReceiptEXit, doc.Quantity);
                    _productionOrdersLineService.BackFlushItemsOfStage(EBSU, po, ReceiptEXit, doc.Quantity);
                    _productionOrdersLineService.FindLineByItemCode(po, doc.ResCode, doc.StageId); //set the doc to the line of the resCode;
                    AddReleaseQtyToOworLinesReceipt(EBSU, po, ReceiptProd, doc.Quantity);
                    if (po.ProductionOrderOrigin ==
                        BoProductionOrderOriginEnum.bopooSalesOrder) //only for emballage resource type
                    {
                        _documentService.AddQtyToDeliveryDraftDoc(EBSU,
                            new DocumentModel()
                            {
                                DocEntry = po.ProductionOrderOriginEntry,
                                ObjectType = "S"
                            });
                    }

                    _documentService.Add(EBSU, ReceiptEXit);
                    _documentService.Add(EBSU, ReceiptProd);
                    return;


            }

            throw new Exception("bad type of resource");
        }


        public void UpdateDate(Company EBSU, UpdateOworDto updateDoc)
        {
            ProductionOrders po = GetDoc(EBSU, updateDoc.DocEntry);
            switch (updateDoc.TypeOfRouting)
            {
                case 'E':
                    po.DueDate = updateDoc.Date;
                    po.UpdateAllocation = BoUpdateAllocationEnum.bouaRunCalculation;
                    po.RoutingDateCalculation = ResourceAllocationEnum.raEndDateBackwards;
                    SetUpEndDateBackwardRoutingDate(EBSU, po, updateDoc.Date);
                    break;
                case 'S':
                    po.StartDate = updateDoc.Date;
                    po.UpdateAllocation = BoUpdateAllocationEnum.bouaRunCalculation;
                    po.RoutingDateCalculation = ResourceAllocationEnum.raStartDateForwards;
                    SetUpStartDateFowardRoutingDate(EBSU, po, updateDoc.Date);
                    break;
            }

            Update(EBSU, po);



            if (po.UserFields.Fields.Item($"U_RoutingNum").Value ==
                "SCIE") //scie parce que le opor est fictif dans ce cas-ci
            {
                Documents oporDoc = _documentService.GetDoc(EBSU, BoObjectTypes.oPurchaseOrders,
                    Convert.ToInt32(po.UserFields.Fields.Item("U_WorkOrderRef").Value));
                _documentService.ChangeDate(oporDoc, updateDoc.Date);
                _documentService.Update(EBSU, oporDoc);
            }
        }

        public void AddReleaseQtyToOworLinesReceipt(Company EBSU, ProductionOrders po, SAPbobsCOM.Documents ReceiptProd,
            double qty)
        {
            ReceiptProd.Lines.BaseEntry = po.AbsoluteEntry;
            ReceiptProd.Lines.BaseType = 202;
            ReceiptProd.Lines.TransactionType = SAPbobsCOM.BoTransactionTypeEnum.botrntComplete;
            ReceiptProd.Lines.Quantity = qty;
            ReceiptProd.Lines.WarehouseCode = po.Warehouse;
            ReceiptProd.Lines.BinAllocations.AllowNegativeQuantity = BoYesNoEnum.tYES;
            ReceiptProd.Lines.BinAllocations.Quantity = qty;
            ReceiptProd.Reference2 = po.AbsoluteEntry.ToString();

            if (po.UserFields.Fields.Item("U_toBinCode").Value.Equals(""))
            {
                string toBincodeRes =
                    _context.Orscs.FirstOrDefault(x => po.Lines.ItemNo == x.VisResCode).UToBinCode ?? "";
                if (toBincodeRes != "")
                {
                    po.UserFields.Fields.Item("U_toBinCode").Value = toBincodeRes;
                }
                else po.UserFields.Fields.Item("U_toBinCode").Value = "WIP";
            }

            int binAbsEntry = _obinService
                .GetBinDto(po.Warehouse + "-" + (po.UserFields.Fields.Item("U_toBinCode").Value ?? "WIP"))
                .BinAbsEntry;
            ;
            Debug.WriteLine("toBinCode:" + binAbsEntry);
            ReceiptProd.Lines.BinAllocations.BinAbsEntry = binAbsEntry;
            ReceiptProd.Lines.Add();

        }

        public void PopulateOworWithGivenResourceAndItem(ProductionOrders po, IList<ProductionOrdersLineModel> lines,
            Dictionary<string, List<ProductionOrdersLineModel>> ressourceByStageName,
            Dictionary<int, string> nameByStageId)
        {
            int stageId = 1;
            for (int m = 0; m < lines.Count; m++) //creation
            {
                if (stageId == lines[m]
                        .StageId) //regarde si cest la premiere loop dans ce stage si non on skip lajout des resource car celle ci doit tjr etre au debut dans le cas contraire on les ajoute toute
                {
                    List<string> nameList = new List<string>(ressourceByStageName.Keys);
                    if (nameList.Contains(
                            nameByStageId[stageId])) //on regarde si le stage contient bien les resource dans le bon stage
                    {
                        List<ProductionOrdersLineModel> ressourcesByStage = ressourceByStageName[nameByStageId[stageId]];
                        ressourcesByStage.ForEach(x => _productionOrdersLineService.AddProductionOrderLine(po,new ProductionOrdersLineModel(){StageId = x.StageId,
                            ItemCode=x.ItemCode,
                            ItemType=x.ItemType,
                            Warehouse = x.Warehouse,IssueMethod = x.IssueMethod,BaseQty = x.BaseQty,U_Pull = x.U_Pull,FromBin = x.FromBin,
                            U_BOMFLUSH = x.U_BOMFLUSH})); //rajoute toutes les resource du stage
                    }



                    stageId++;

                }

                _productionOrdersLineService.AddProductionOrderLine(po, new ProductionOrdersLineModel(){
                   StageId = lines[m].StageId,ItemCode = lines[m].ItemCode,ItemType = lines[m].ItemType,Warehouse = po.Warehouse,
                   IssueMethod = lines[m].IssueMethod,BaseQty = lines[m].BaseQty,U_Pull = lines[m].U_Pull,FromBin = lines[m].FromBin}); //ajout d'item


            }

            //delete first row which is an empty default line
            po.Lines.SetCurrentLine(0);
            po.Lines.Delete();
        }

        public void
            UpdateResourceStatus(Company EBSU, ProductionOrdersLineModel poLine) //S:Stop, I : started , C:complete
        {
            ProductionOrders po = (ProductionOrders)EBSU.GetBusinessObject(BoObjectTypes.oProductionOrders);
            po.GetByKey(poLine.DocEntry);

            _productionOrdersLineService.FindLineByItemCode(po, poLine.ItemCode, poLine.StageId);

                ProductionOrders_Lines resourceLine = po.Lines; //save the line into an object to keep it
            resourceLine.UserFields.Fields.Item("U_rowStatus").Value =
                poLine.Status; //change the status of one row not used by sap but only by us
            string flushType =
                po.Lines.UserFields.Fields.Item("U_BOMflush").Value.ToString(); //get the type of back flush
            if (flushType == "S" ||
                flushType ==
                "W") //mettre les items en in progress seulement si la resource est de type Stage
            {
                _productionOrdersLineService.UpdateItemsRowStatusOfStage(po, poLine.StageId, poLine.Status);
            }

            switch (poLine.Status)
            {
                case "I":
                    if (_context.Wor4s.ToList().First(x =>
                            x.StageId.Equals(poLine.StageId) && x.DocEntry.Equals(poLine.DocEntry)).Status !=
                        "I") //si le stage n'est pas commencer le commencer
                    {
                        _productionOrdersLineService.UpdateStatusOfStage(poLine.DocEntry, poLine.StageId, poLine.Status);
                    }


                    break;
                case "C":
                    var count = _context.Wor1s.Count(x =>
                        x.StageId.Equals(poLine.StageId) && x.DocEntry.Equals(poLine.DocEntry) &&
                        x.ItemCode != poLine.ItemCode &&
                        x.ItemType == 290 && x.URowStatus != poLine.Status);
                    if (
                        count == 0) //regarde si cest la derniere resource complete et si cest le cas met le stage en completé
                    {
                        _productionOrdersLineService.UpdateStatusOfStage(poLine.DocEntry, poLine.StageId, poLine.Status);
                    }

                    if (flushType == "W")
                    {
                        UpdateStatusOwor(po, poLine.Status);
                    }

                    break;
            }

            Update(EBSU, po);
        }


        /// <summary>
        /// ///////////////////
        /// </summary>
        /// <param name="EBSU"></param>
        /// <param name="doc"></param>
        /// <returns></returns>
        public void UpdateResourceDate(Company EBSU, ProductionOrdersLineModel doc)
        {
            ProductionOrders po = GetDoc(EBSU, doc.DocEntry);
            Dictionary<int, short?> offSetDaysByStageId = new Dictionary<int, short?>();

            SetUpStartDateForWardFromGivenResourceAndDateForDoc(EBSU, po, offSetDaysByStageId, doc.ItemCode,
                doc.StartDate /*,tempPo*/);
            for (int i = 0; i < po.Stages.Count; i++)
            {
                po.Stages.SetCurrentLine(i);
                Debug.WriteLine(po.Stages.StageID + " " + po.Stages.StartDate + " " + po.Stages.EndDate);
            }

            ProductionOrders startPo = GetDoc(EBSU, doc.DocEntry);
            startPo.StartDate = po.StartDate;
            Update(EBSU, startPo);
            ProductionOrders tempPo = GetDoc(EBSU, po.AbsoluteEntry);
            tempPo.DueDate = po.DueDate;
            tempPo.RoutingDateCalculation = ResourceAllocationEnum.raStartDateForwards;
            tempPo.UpdateAllocation = BoUpdateAllocationEnum.bouaRunCalculation;
            for (int i = 0; i < tempPo.Stages.Count; i++)
            {
                tempPo.Stages.SetCurrentLine(i);
                tempPo.Stages.StartDate = po.StartDate;
                tempPo.Stages.EndDate = po.StartDate;
            }

            Update(EBSU, tempPo);

            ProductionOrders updatedPo = GetDoc(EBSU, doc.DocEntry);
            for (int i = 0; i < updatedPo.Stages.Count; i++)
            {
                updatedPo.Stages.SetCurrentLine(i);
                po.Stages.SetCurrentLine(i);
                updatedPo.Stages.StartDate = po.Stages.StartDate;
                updatedPo.Stages.EndDate = po.Stages.EndDate;
            }

            Update(EBSU, updatedPo);
            //if (result.Key)
            //{
            //    foreach (var offSet in offSetDaysByStageId)
            //    {
            //        wor4Service.ChangeOffSetDaysOfStage(po, offSet.Key, offSet.Value);
            //    }
            //}


        }

        //public void ChangeStartDateOfDocumentWithoutAffectingResources(Company EBSU, int docEntry, DateTime startDate)
        //{
        //    ProductionOrders po = GetDoc(EBSU, docEntry);
        //    po.StartDate=startDate;
        //    Update(EBSU, po, 0);

        //}
        public void SetUpStartDateForWardFromGivenResourceAndDateForDoc(Company EBSU, ProductionOrders po,
            Dictionary<int, short?> offSetDaysByStageId, string resource, DateTime startDate /*, ProductionOrders tempPo*/)
        {
            int currentStage = 0;
            DateTime currentStartDate = startDate;
            DateTime lastEndDate;

            if (_productionOrdersLineService.GoToResource(po, resCode: resource)) //go to first resource if doesnt exist return error
            {

                currentStage = po.Lines.StageID; //set the current starting stage
                po.Stages.SetCurrentLine(po.Lines.StageID - 1);
                Debug.WriteLine("Current resource: " + po.Lines.ItemNo + " startDate: " + currentStartDate);
                po.Stages.StartDate = startDate; //set  the new start date of the stage
                Debug.WriteLine("stage: " + currentStage + " start:" + po.Stages.StartDate);
                if (currentStage != 1) //get stage
                {
                    po.Stages.SetCurrentLine(currentStage - 2); //get the previous stage
                    DateTime previousEndDate = po.Stages.EndDate;
                    Debug.WriteLine("stage: " + currentStage + " " + Convert.ToInt16(startDate.Day - previousEndDate.Day));
                    offSetDaysByStageId.Add(currentStage, Convert.ToInt16(startDate.Day - previousEndDate.Day));
                    po.Stages.SetCurrentLine(currentStage - 1);




                }
                else //is first stage
                {
                    //ChangeStartDateOfDocumentWithoutAffectingResources(EBSU,po, startDate);
                    po.StartDate = startDate;

                }

                po.Lines.ResourceAllocation = ResourceAllocationEnum.raStartDateForwards;
                _productionOrdersLineService.GoToFirstResourceOfGivenStage(po, po.Lines.StageID);
                lastEndDate = GetEndDateFromStartDateForGivenLine(po, currentStartDate);
                Debug.WriteLine("Current resource: " + po.Lines.ItemNo + " endDate: " + lastEndDate);
                DateTime currentEndDate = lastEndDate;
                while (_productionOrdersLineService.GoToNextResource(po))
                {
                    Debug.WriteLine("Current resource: " + po.Lines.ItemNo + " startDate: " + currentStartDate);
                    if (currentStage != po.Lines.StageID)
                    {

                        if (po.Stages.Count > currentStage)
                        {
                            po.Stages.SetCurrentLine(currentStage);
                            var nextStartDate = po.Stages.StartDate;
                            po.Stages.SetCurrentLine(currentStage - 1);
                            Debug.WriteLine("stage: " + (currentStage + 1) + " " +
                                            Convert.ToInt16(nextStartDate.Day - currentEndDate.Day));
                            if (DateTime.Compare(nextStartDate, currentEndDate) >= 0)
                            {
                                Debug.WriteLine(nextStartDate + " is higher than " + currentEndDate);
                                offSetDaysByStageId.Add(currentStage + 1,
                                    Convert.ToInt16(nextStartDate.Day - currentEndDate.Day));


                                break;
                            }
                        }


                        po.Stages.EndDate = currentEndDate;
                        currentStage++;
                        po.Stages.SetCurrentLine(currentStage - 1);
                        offSetDaysByStageId.Add(currentStage, 0);
                        currentStartDate = currentEndDate;
                        po.Stages.StartDate = currentStartDate;
                    }

                    var resultEndDateFromResource = GetEndDateFromStartDateForGivenLine(po, currentStartDate);
                    Debug.WriteLine("Current resource: " + po.Lines.ItemNo + " endDate: " + resultEndDateFromResource);
                    if (resultEndDateFromResource > currentEndDate)
                        currentEndDate = resultEndDateFromResource;

                }

                po.Stages.EndDate = currentEndDate;
                if (currentStage == po.Stages.Count)
                {
                    po.DueDate = currentEndDate;
                    //tempPo.DueDate = currentEndDate;
                }


            }
        }

        public DateTime GetEndDateFromStartDateForGivenLine(ProductionOrders po, DateTime startDate)
        {
            double resourceTotalCost = po.Lines.PlannedQuantity;
            DateTime endDate = startDate;
            double availableResource =
                _orcjService.GetAvailableOfResourceForGivenDateExcludingDoc(endDate, po.Lines.ItemNo, po.AbsoluteEntry);
            while (resourceTotalCost > 0 && availableResource > 0)
            {
                resourceTotalCost -= availableResource;
                endDate.AddDays(1);
                availableResource =
                    _orcjService.GetAvailableOfResourceForGivenDateExcludingDoc(endDate, po.Lines.ItemNo, po.AbsoluteEntry);
            }

            return endDate;

        }

        public void SetUpStartDateFowardRoutingDate(Company EBSU, ProductionOrders po, DateTime startDate)
        {
            Dictionary<int, int> OffSetByStageId = new Dictionary<int, int>();

            Recordset recordset = (Recordset)EBSU.GetBusinessObject(BoObjectTypes.BoRecordset);

            recordset.DoQuery("select StageId,U_offsetDays from wor4 where DocEntry=" + po.AbsoluteEntry);
            recordset.MoveFirst();
            for (int i = 0; i < recordset.RecordCount; i++)
            {
                OffSetByStageId.Add(Convert.ToInt32(recordset.Fields.Item(0).Value),
                    Convert.ToInt32(recordset.Fields.Item(1).Value));
                recordset.MoveNext();
            }

            //Routing Date Calculation only for stage no. 2
            int linesCount = po.Lines.Count;
            List<int> stageIds = new List<int>();
            double proportion = 100;
            for (int iLine = 0; iLine < linesCount; iLine++)
            {

                po.Lines.SetCurrentLine(iLine);

                if (po.Lines.ItemType != ProductionItemType.pit_Resource)
                {

                    continue;
                }

                po.Stages.SetCurrentLine(po.Lines.StageID - 1);
                if (!stageIds.Contains(po.Lines.StageID))
                {
                    int offSet = OffSetByStageId[po.Lines.StageID];
                    stageIds.Add(po.Lines.StageID);

                    po.Stages.StartDate = startDate.AddDays(offSet);
                    if (offSet == 0)
                    {
                        po.Stages.CalculationProportion = proportion;
                    }
                    else
                    {
                        po.Stages.CalculationProportion = 100;
                    }

                }

                SAPbobsCOM.CompanyService compService = EBSU.GetCompanyService();
                SAPbobsCOM.RoutingDateCalculationService rdcS =
                    (SAPbobsCOM.RoutingDateCalculationService)compService.GetBusinessService(SAPbobsCOM.ServiceTypes
                        .RoutingDateCalculationService);

                SAPbobsCOM.RoutingDateCalculationInput rdcI =
                    (SAPbobsCOM.RoutingDateCalculationInput)rdcS.GetDataInterface(SAPbobsCOM
                        .RoutingDateCalculationServiceDataInterfaces.rdcsdiCalculationInput);

                //input for Routing Date Calculation
                rdcI.ResourceCode = po.Lines.ItemNo;
                rdcI.CalculateFromDate = po.Stages.StartDate; //start calculation tomorrow
                rdcI.FirstDateProportion = 100; //using 100% of the day resources of first day
                rdcI.ResourceAlloc = ResourceAllocationEnum.raStartDateForwards;
                rdcI.CapacitySum = po.Lines.PlannedQuantity;
                rdcI.WarehouseCode = po.Warehouse;

                //calculate end date for specific row using RoutingDateCalculationService
                SAPbobsCOM.RoutingDateCalculationOutput rdcO = rdcS.Calculate(rdcI);


                Console.WriteLine(startDate.Day + " " + rdcO.ResultDate.Day);
                //use the calculation output
                if (startDate <= rdcO.ResultDate)
                {
                    startDate = rdcO.ResultDate;
                    po.Stages.EndDate = startDate;
                    proportion = rdcO.Proportion;
                }

                //set the due date of header to the last resource end date
                po.DueDate = po.Stages.EndDate;
            }

        }

        public void SetUpEndDateBackwardRoutingDate(Company EBSU, ProductionOrders po, DateTime endDate)
        {
            Dictionary<int, int> OffSetByStageId = new Dictionary<int, int>();

            Recordset recordset = (Recordset)EBSU.GetBusinessObject(BoObjectTypes.BoRecordset);

            recordset.DoQuery("select StageId,U_offsetDays from wor4 where DocEntry=" + po.AbsoluteEntry);
            recordset.MoveFirst();
            for (int i = 0; i < recordset.RecordCount; i++)
            {
                OffSetByStageId.Add(Convert.ToInt32(recordset.Fields.Item(0).Value),
                    Convert.ToInt32(recordset.Fields.Item(1).Value));
                recordset.MoveNext();
            }

            //Routing Date Calculation only for stage no. 2
            int linesCount = po.Lines.Count;
            List<int> stageIds = new List<int>();
            double proportion = 100;
            int offSet = 0;
            var nextEndDate = endDate;
            for (int iLine = linesCount - 1; iLine >= 0; iLine--)
            {

                po.Lines.SetCurrentLine(iLine);

                if (po.Lines.ItemType != ProductionItemType.pit_Resource)
                {

                    continue;
                }

                po.Stages.SetCurrentLine(po.Lines.StageID - 1);
                if (!stageIds.Contains(po.Lines.StageID))
                {
                    offSet = OffSetByStageId[po.Lines.StageID];
                    stageIds.Add(po.Lines.StageID);

                    po.Stages.EndDate = nextEndDate;
                    po.Stages.CalculationProportion = 100;

                }

                SAPbobsCOM.CompanyService compService = EBSU.GetCompanyService();
                SAPbobsCOM.RoutingDateCalculationService rdcS =
                    (SAPbobsCOM.RoutingDateCalculationService)compService.GetBusinessService(SAPbobsCOM.ServiceTypes
                        .RoutingDateCalculationService);

                SAPbobsCOM.RoutingDateCalculationInput rdcI =
                    (SAPbobsCOM.RoutingDateCalculationInput)rdcS.GetDataInterface(SAPbobsCOM
                        .RoutingDateCalculationServiceDataInterfaces.rdcsdiCalculationInput);

                //input for Routing Date Calculation
                rdcI.ResourceCode = po.Lines.ItemNo;
                rdcI.CalculateFromDate = po.Stages.EndDate;
                rdcI.FirstDateProportion = 100; //using 100% of the day resources of first day
                rdcI.ResourceAlloc = ResourceAllocationEnum.raEndDateBackwards;
                rdcI.CapacitySum = po.Lines.PlannedQuantity;
                rdcI.WarehouseCode = po.Warehouse;

                //calculate end date for specific row using RoutingDateCalculationService
                SAPbobsCOM.RoutingDateCalculationOutput rdcO = rdcS.Calculate(rdcI);




                //use the calculation output

                Console.WriteLine(endDate.Day + " " + rdcO.ResultDate.Day);
                if (endDate >= rdcO
                        .ResultDate) //dans le cas ou il y plus que une resource dans le stage si la start date est plus tot alors la end date du prochain stage est plus tot aussi sinon le changement est ignorer et on passe a la prochaine ligne
                {
                    endDate = rdcO.ResultDate;
                    po.Stages.StartDate = endDate;
                    nextEndDate = endDate.AddDays(-offSet); //prochaine end date
                }

                po.StartDate = po.Stages.StartDate; //recule la date du production order

            }

        }
    }
}
