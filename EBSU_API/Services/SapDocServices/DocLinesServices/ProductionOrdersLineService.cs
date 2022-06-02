using System.Diagnostics;
using EBSU_API.Services.SapDocServices.DocLinesServices.Interface;
using EBSUStandardLibrary.MDL.SapModel;
using EBSUStandardLibrary.MDL.StockTransferEntities;
using EBSUStandardLibrary.Models;
using EBSUStandardLibrary.Services.SapReadServices.FactoryStructure.Interface;
using EBSUStandardLibrary.Services.SapReadServices.ProductionOrders.Interface;
using EBSUStandardLibrary.Utilities.Converter;
using SAPbobsCOM;

namespace EBSU_API.Services.SapDocServices.DocLinesServices
{
    public class ProductionOrdersLineService:IProductionOrdersLineService
    {
        private readonly SapContext _context;
        private readonly IWor4Service _wor4Service;
        private readonly IObinService _obinService;
        private const string getResourceByStageOfRouting =
            "select bs.Name,bs.SeqNum,r.ResCode,type,b.Warehouse,Quantity,b.IssueMthd,U_PullYN,U_BOMflush,U_fromBinCode " +
            "from itt1 b join orsc r on r.ResCode = b.Code " +
            "join itt2 bs on bs.Father = b.Father and bs.StageId = b.StageId " +
            "join orst s on s.AbsEntry = bs.StgEntry " +
            "where b.father = '{0}' " +
            "order by b.VisOrder";


        public ProductionOrdersLineService(SapContext context, IWor4Service wor4Service)
        {
            _context = context;
            _wor4Service = wor4Service;
        }

        public void AddReleaseQtyToResourceLinesReceipt(ProductionOrders po, Documents ReceiptExit, double qty)
        {



            ReceiptExit.Lines.BaseEntry = po.AbsoluteEntry;
            ReceiptExit.Lines.BaseType = 202;
            ReceiptExit.Lines.BaseLine = po.Lines.LineNumber;
            ReceiptExit.Reference2 = po.AbsoluteEntry.ToString();
            double divider = _wor4Service.GetDividerOfStage(po.AbsoluteEntry, po.Lines.StageID);
            double allocatedQty = qty / divider * po.Lines.BaseQuantity;
            Debug.WriteLine("Resourceqty allocated= " + allocatedQty);
            ReceiptExit.Lines.Quantity = allocatedQty;

            ReceiptExit.Lines.Add();


        }
        public void UpdateItemsRowStatusOfStage(ProductionOrders po, int stageId, string status)
        {
            for (int n = 0; n < po.Lines.Count; n++)
            {
                po.Lines.SetCurrentLine(n);
                if (po.Lines.ItemType == ProductionItemType.pit_Item && po.Lines.StageID == stageId)
                {
                    po.Lines.UserFields.Fields.Item("U_rowStatus").Value = status;

                }

            }
            //SAPbobsCOM.Recordset rset = (Recordset)EBSU.GetBusinessObject(BoObjectTypes.BoRecordset);
            //rset.DoQuery($"update wor1 set U_RowStatus='{status}' where docEntry = {docEntry} and stageId= {stageId} and ItemType = 4 ");
        }
        public void AddProductionOrderLine(ProductionOrders productionOrdersLine, ProductionOrdersLineModel docDto)
        {
            productionOrdersLine.Lines.Add();
            productionOrdersLine.Lines.StageID = docDto.StageId;
            productionOrdersLine.Lines.ItemNo = docDto.ItemCode;
            productionOrdersLine.Lines.ItemType = docDto.ItemType;
            productionOrdersLine.Lines.Warehouse = docDto.Warehouse;
            productionOrdersLine.Lines.ProductionOrderIssueType = docDto.IssueMethod;
            productionOrdersLine.Lines.BaseQuantity = docDto.BaseQty;
            if (docDto.ItemType == ProductionItemType.pit_Item)
            {
                productionOrdersLine.Lines.UserFields.Fields.Item("U_PullYN").Value = docDto.U_Pull;

                productionOrdersLine.Lines.UserFields.Fields.Item("U_fromBinCode").Value = docDto.FromBin;
            }
            if (docDto.ItemType == ProductionItemType.pit_Resource)
                productionOrdersLine.Lines.UserFields.Fields.Item("U_BOMflush").Value = docDto.U_BOMFLUSH;
        }
        public Dictionary<string, List<ProductionOrdersLineModel>> GetResourceByStageOfRouting(Company EBSU, string routingNum) //ressource per stage of given routing
        {
            Recordset recordset = (Recordset)EBSU.GetBusinessObject(BoObjectTypes.BoRecordset);
            Dictionary<string, List<ProductionOrdersLineModel>> ressourceByStageName =
                new Dictionary<string, List<ProductionOrdersLineModel>>();
            recordset.DoQuery(string.Format(getResourceByStageOfRouting, routingNum));
            recordset.MoveFirst();
            for (int i = 0;
                i < recordset.RecordCount;
                i++) //fill the dict of ressource by stage of the destination routing
            {
                if (ressourceByStageName.ContainsKey(recordset.Fields.Item(0).Value.ToString())) //if stage is already in our dict 
                {
                    ressourceByStageName[recordset.Fields.Item(0).Value.ToString()].Add(new ProductionOrdersLineModel
                    {
                        StageId = Convert.ToInt32(recordset.Fields.Item(1).Value),
                        ItemCode = recordset.Fields.Item(2).Value.ToString(),
                        ItemType = SAPBoObjectConverter.ToProductionItemType(
                            Convert.ToInt32(recordset.Fields.Item(3).Value)),
                        Warehouse = recordset.Fields.Item(4).Value.ToString(),
                        BaseQty = Convert.ToDouble(recordset.Fields.Item(5).Value.ToString()),
                        IssueMethod = SAPBoObjectConverter.ToBoIssueMethod(recordset.Fields.Item(6).Value.ToString()),
                        U_Pull = recordset.Fields.Item(7).Value.ToString(),
                        U_BOMFLUSH = recordset.Fields.Item(8).Value.ToString(),
                        FromBin = recordset.Fields.Item(8).Value.ToString()
                    });
                    recordset.MoveNext();
                    continue;
                }

                ressourceByStageName.Add(recordset.Fields.Item(0).Value.ToString(),
                    new
                        List<ProductionOrdersLineModel>() //if not add a new stage as a key and a the selected resource to this one
                        {
                            new ProductionOrdersLineModel
                            {
                                StageId = Convert.ToInt32(recordset.Fields.Item(1).Value),
                                ItemCode = recordset.Fields.Item(2).Value.ToString(),
                                ItemType = SAPBoObjectConverter.ToProductionItemType(
                                    Convert.ToInt32(recordset.Fields.Item(3).Value)),
                                Warehouse = recordset.Fields.Item(4).Value.ToString(),
                                BaseQty = Convert.ToDouble(recordset.Fields.Item(5).Value.ToString()),
                                IssueMethod =
                                    SAPBoObjectConverter.ToBoIssueMethod(recordset.Fields.Item(6).Value.ToString()),
                                U_Pull = recordset.Fields.Item(7).Value.ToString(),
                                U_BOMFLUSH = recordset.Fields.Item(8).Value.ToString(),
                                FromBin = recordset.Fields.Item(8).Value.ToString()
                            }
                        });
                recordset.MoveNext();
            }

            return ressourceByStageName;
        }
        public void FindLineByItemCode(ProductionOrders po, string itemCode, int stageId)
        {
            for (int i = 0; i < po.Lines.Count; i++)
            {
                po.Lines.SetCurrentLine(i);
                if (po.Lines.StageID == stageId && po.Lines.ItemNo == itemCode)
                {
                    return;
                }

            }
            throw new Exception($"Couldn't find item: {itemCode} in doc {po.AbsoluteEntry}");
        }
        public bool GoToResource(ProductionOrders po, string resCode)
        {
            for (int i = 0; i < po.Lines.Count; i++)
            {
                po.Lines.SetCurrentLine(i);
                if (po.Lines.ItemNo == resCode)
                {
                    return true;
                }

            }

            return false;
            //throw new Exception($"Couldn't find resource: {resCode} in doc {po.AbsoluteEntry}");
        }
        public bool GoToNextResource(ProductionOrders po, string currentResource = "") //return false if no resource found
        {
            if (currentResource == "")
                currentResource = po.Lines.ItemNo;
            for (int i = po.Lines.VisualOrder; i < po.Lines.Count; i++)
            {
                po.Lines.SetCurrentLine(i);
                if (po.Lines.ItemType == ProductionItemType.pit_Resource && po.Lines.ItemNo != currentResource)
                {
                    return true;
                }

            }

            return false;
        }
        public void GoToFirstResourceOfGivenStage(ProductionOrders po, int stageId)
        {
            for (int i = po.Lines.VisualOrder; i < po.Lines.Count; i++)
            {
                po.Lines.SetCurrentLine(i);
                if (po.Lines.ItemType == ProductionItemType.pit_Resource && po.Lines.StageID == stageId)
                {
                    return;
                }

            }
            throw new Exception($"the stage: {stageId} in doc {po.AbsoluteEntry} doesn't have any resource");
        }

        public void BackFlushItemsOfStage(Company EBSU, ProductionOrders po, Documents ReceiptExit, double qty)
        {
            var stageId = po.Lines.StageID;
            po.Lines.SetCurrentLine(0);
            for (int i = 0; i < po.Lines.Count; i++)
            {
                po.Lines.SetCurrentLine(i);
                if (po.Lines.ItemType == ProductionItemType.pit_Item && po.Lines.StageID == stageId)
                {
                    ReceiptExit.Lines.BaseEntry = po.AbsoluteEntry;
                    ReceiptExit.Lines.BaseType = 202;
                    double divider = _wor4Service.GetDividerOfStage(po.AbsoluteEntry, stageId);
                    double allocatedQty = qty / divider * po.Lines.BaseQuantity;
                    Debug.WriteLine("itemqty allocated= " + allocatedQty);
                    ReceiptExit.Lines.Quantity = allocatedQty;
                    ReceiptExit.Lines.BaseLine = po.Lines.LineNumber;

                    ReceiptExit.Lines.BinAllocations.AllowNegativeQuantity = BoYesNoEnum.tYES;
                    ReceiptExit.Lines.BinAllocations.Quantity = allocatedQty;
                    string binCode;
                    var itemFromBinCode = po.Lines.UserFields.Fields.Item("U_fromBinCode").Value.ToString() ?? "";
                    if (itemFromBinCode == "")
                    {
                        binCode = po.Warehouse + "-" + _wor4Service.GetDefaultBinCodeOfStage(po.AbsoluteEntry, stageId);
                    }
                    else
                    {
                        binCode = po.Warehouse + "-" + po.Lines.UserFields.Fields.Item("U_fromBinCode").Value.ToString();

                    }
                    Debug.WriteLine("backFlushItemFrom: " + binCode);
                    BinDTO bin = _obinService.GetBinDto(binCode);
                    ReceiptExit.Lines.BinAllocations.BinAbsEntry = bin.BinAbsEntry;
                    ReceiptExit.Lines.BinAllocations.Add();
                    ReceiptExit.Lines.Add();
                }
            }

        }
        public List<ProductionOrdersLineModel> GetProductionOrderLineByDocEntry(Company EBSU, int docEntry)
        {
            List<ProductionOrdersLineModel> lines = new List<ProductionOrdersLineModel>();
            ProductionOrders po = (ProductionOrders)EBSU.GetBusinessObject(BoObjectTypes.oProductionOrders);
            po.GetByKey(docEntry);

            for (int n = 0; n < po.Lines.Count; n++)//delete
            {
                if (po.Lines.ItemType != ProductionItemType.pit_Resource)
                {
                    ProductionOrdersLineModel line = new ProductionOrdersLineModel { StageId = po.Lines.StageID, ItemCode = po.Lines.ItemNo, ItemType = po.Lines.ItemType, Warehouse = po.Lines.Warehouse, IssueMethod = po.Lines.ProductionOrderIssueType, BaseQty = po.Lines.BaseQuantity, U_Pull = po.Lines.UserFields.Fields.Item("U_PullYN").Value.ToString() };
                    lines.Add(line);

                }

            }
            return lines;
        }
        public IList<ProductionOrdersLineModel> DeleteAllLineOfOworAndSavingItems(ProductionOrders po)
        {
            IList<ProductionOrdersLineModel> lines = new List<ProductionOrdersLineModel>();
            po.Lines.SetCurrentLine(0);
            int count = po.Lines.Count;
            for (int n = 0; n < count; n++) //delete
            {
                if (po.Lines.ItemType != ProductionItemType.pit_Resource)
                {
                    ProductionOrdersLineModel line = new ProductionOrdersLineModel
                    {
                        StageId = po.Lines.StageID,
                        ItemCode = po.Lines.ItemNo,
                        ItemType = po.Lines.ItemType,
                        Warehouse = po.Lines.Warehouse,
                        IssueMethod = po.Lines.ProductionOrderIssueType,
                        BaseQty = po.Lines.BaseQuantity,
                        U_Pull = po.Lines.UserFields.Fields.Item("U_PullYN").Value.ToString(),
                        FromBin = po.Lines.UserFields.Fields.Item("U_fromBinCode").Value.ToString()

                    };
                    lines.Add(line);

                }

                po.Lines.Delete();

            }

            return lines;
        }
        public void ChangeOffSetDaysOfStage(ProductionOrders po, int stageId, short? offSetDays)
        {

                var wor4 = _context.Wor4s.First(x => x.DocEntry == po.AbsoluteEntry && x.StageId == stageId);
                wor4.UOffsetDays = offSetDays;


                _context.Update(wor4);
                _context.SaveChanges();
            
        }
        public Dictionary<int, string> GetStageNameByStageId(ProductionOrders_Stages stages)
        {
            Dictionary<int, string> nameByStageId = new Dictionary<int, string>();
            for (int i = 0; i < stages.Count; i++)
            {
                stages.SetCurrentLine(i);
                nameByStageId.Add(Convert.ToInt32(stages.StageID), stages.Name);

            }

            return nameByStageId;
        }
        public void AffectChangesToStages(string routingNum, ProductionOrders po)
        {

                var wor4s = _context.Wor4s.Where(x => x.DocEntry == po.AbsoluteEntry).ToList();
                foreach (var wor4 in wor4s)
                {
                    var route = _context.Itt2s.First(x => x.Father == routingNum && x.SeqNum == wor4.StageId);
                    if (route != null)
                    {
                        wor4.UOffsetDays = route.UOffsetDays;
                        wor4.UDfltFromBinCode = route.UDfltFromBinCode;
                    }

                }

                wor4s.ForEach(x => _context.Update(x));
                _context.SaveChanges();
            
        }
        public void UpdateStatusOfStage(int docEntry, int stageId, string status)//I: in progress P: planned C: completed
        {

                //SAPbobsCOM.Recordset Rset = (Recordset)ConnectionFactory.Instance.GetSapCompany().GetBusinessObject(BoObjectTypes.BoRecordset);
                //Rset.DoQuery($"update wor4 set Status = '{status}' where DocEntry= {po.AbsoluteEntry} and StageId={po.Lines.StageID}; update wor1 set Status = '{status}' where DocEntry= {po.AbsoluteEntry} and StageId={po.Lines.StageID}");
                var wor1 = _context.Wor1s.Where(x => x.DocEntry == docEntry && x.StageId == stageId).ToList();
                var wor4 = _context.Wor4s.FirstOrDefault(x => x.DocEntry == docEntry && x.StageId == stageId);
                wor4.Status = status;
                _context.Update(wor4);
                wor1.ForEach(x => x.Status = status);
                wor1.ForEach(x => _context.Update(x));
                _context.SaveChanges();
            
        }
    }
}
