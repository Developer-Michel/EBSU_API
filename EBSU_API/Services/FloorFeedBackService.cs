//using System.Runtime.InteropServices.WindowsRuntime;
using EBSU_API.Services;
using EBSU_API.Services.SapDocServices;
using EBSU_API.Services.SapDocServices.SapDocLinesServices;
using EBSUStandardLibrary.MDL;
using EBSUStandardLibrary.MDL.DataStructure;
using EBSUStandardLibrary.MDL.FloorFeedBack;
using EBSUStandardLibrary.MDL.SapModel;
using SAPbobsCOM;
using System.Diagnostics;
using EBSU_API.DAO;
using EBSU_API.Models;
using EBSU_API.Services.Interface;
using EBSU_API.Services.SapDocServices.Interface;
using EBSUStandardLibrary.MDL.SapModel.DocLineModel;
using EBSUStandardLibrary.MDL.SapModel.ResourceHierarchy;
using EBSUStandardLibrary.Models;
using EBSUStandardLibrary.Models.SapModelsStruct;

namespace EBSU_API.Controllers
{
    public class FloorFeedBackService:IFloorFeedBackService
    {
        private readonly SapContext _context;
        private readonly IProductionOrdersService _productionOrdersService;
        private readonly IDocumentService _documentService;
        private readonly IInmemoryDao _inMemoryDao;

        private readonly AppSettings _appSettings;
        //private const string getReleasedProductionOrders = "select DocEntry, DocNum, U_WorkOrderRef, ItemCode, PlannedQty, CmpltQty, Warehouse, StartDate, StageNames = JSON_VALUE(REPLACE((SELECT _ = line.Name FROM WOR4 line WHERE line.DocEntry = wo.DocEntry FOR JSON PATH),'\"},{\"_\":\"',','),'$[0]._') from OWOR wo"; //+ " where Status = 'R'"; Use on the release
        //private const string getReleasedProductionOrdersWithWhsCode = "select DocEntry, DocNum, U_WorkOrderRef, ItemCode, PlannedQty, CmpltQty, Warehouse, StartDate, StageNames = JSON_VALUE(REPLACE((SELECT _ = line.Name FROM WOR4 line WHERE line.DocEntry = wo.DocEntry FOR JSON PATH),'\"},{\"_\":\"',','),'$[0]._') from OWOR wo where Warehouse = "; //+ " where Status = 'R'"; Use on the release
        public FloorFeedBackService(IDocumentService documentService, IInmemoryDao inMemoryDao, IProductionOrdersService productionOrdersService, SapContext context)
        {
            _documentService = documentService;
            _inMemoryDao = inMemoryDao;
            _productionOrdersService = productionOrdersService;
            _context = context;
        }


        public void AddOporReleaseQtyForSaw(Company EBSU,AddProductionQtyDto doc)
        {
            Documents receiptProd = (Documents)EBSU.GetBusinessObject(BoObjectTypes.oPurchaseDeliveryNotes);

            var owor = _context.Owors.First(x => x.DocEntry == doc.DocEntry); 
            if (!_context.Opors.Any(x => x.DocNum == Convert.ToInt32(owor.UWorkOrderRef))) throw new Exception("no opor exist with this doc num");
         
            var opor = _context.Opors.First(x => x.DocNum == Convert.ToInt32(owor.UWorkOrderRef));

            double totalQty = Convert.ToInt32(_context.Por1s.Where(x => x.DocEntry == opor.DocEntry).Sum(x => x.Quantity));
            double melamineQty = Math.Round((doc.Quantity / totalQty * 100), 3);
            Debug.WriteLine(melamineQty);
            _productionOrdersService.AddReleaseQty(EBSU, doc);
            _documentService.AddItemQtyOfDocInReceiptWithLine(_documentService.GetDoc(EBSU, BoObjectTypes.oPurchaseOrders, opor.DocEntry), receiptProd, doc.LineNumOpor,doc.Quantity);
        }

        public int CreateWorkOrderAfterNestingCreation(Company EBSU, GenerateProductionOrdersDto generateDto)
        {
            var docEntry =
                _productionOrdersService.GenerateWorkOrdersFromNothing(EBSU,new ProductionOrdersModel(){ItemCode = generateDto.ItemCode,
                    StartDate = generateDto.Date,
                    EndDate = generateDto.Date,
                    PlannedQty = generateDto.Quantity,
                    ReceiptBin = generateDto.ReceiptBin, WorkOrderRef = generateDto.WorkOrderRef,Father = generateDto.Father});


            _productionOrdersService.ChangeRoutingDocumentProductionOrder(EBSU,new UpdateOworDto(){DocEntry = docEntry, WhsCode = generateDto.WhsCode });
            var wor4s = _context.Wor4s.Where(x => x.DocEntry == docEntry).ToList();
            foreach (var wor4 in wor4s)
            {
                wor4.UDfltFromBinCode = generateDto.FromBinCode;
                _context.Update(wor4);
            }
            var i = _context.SaveChanges();
            return docEntry;
        }
        public void CreateSawNesting(Company EBSU,GenerateNestingDTO dto)
        {
            ProductionOrders po = (ProductionOrders)EBSU.GetBusinessObject(BoObjectTypes.oProductionOrders);
            int docEntry = _productionOrdersService.GenerateWorkOrdersFromNothing(EBSU, new ProductionOrdersModel(){ItemCode="SCIE",StartDate = dto.Date, EndDate = dto.Date, PlannedQty = dto.QuantityOfMelamine,  ReceiptBin = dto.ReceiptBin });
            var resourceTimeConverter = dto.TimeOfResource / dto.QuantityOfMelamine;
            _productionOrdersService.ChangeRoutingDocumentProductionOrder(EBSU, new UpdateOworDto(){DocEntry = docEntry,WhsCode = dto.WhsCode}, resourceTimeConverter);
            po.GetByKey(docEntry);

            var newOporDocEntry = _documentService.CreateDoc(EBSU,
                new DocumentModel
                {
                    CardCode = "F0000041",
                    NumAtCard = dto.NumAtCard,
                    DocDate = po.StartDate,
                    DocDueDate = po.DueDate,
                    Series = 62,
                    ObjectType = "P"
                });
            po.Lines.SetCurrentLine(po.Lines.Count - 1);
            po.Lines.ItemNo = dto.MelamineCode;
            po.UserFields.Fields.Item("U_WorkOrderRef").Value =
                $"{_context.Opors.First(x => x.DocEntry == newOporDocEntry).DocNum}";
            _productionOrdersService.Update(EBSU, po);
            var wor4 = _context.Wor4s.First(x => x.DocEntry == docEntry);
            wor4.UDfltFromBinCode = dto.FromBinCode;
            _context.Update(wor4);
                    
            _productionOrdersService.Update(EBSU, po);
        }

        public void ReleaseNesting(Company EBSU, int docEntry)
        {
            List<int> allSubWorkOrdersDocEntry = _context.Owors.Where(x => x.UFatherWodocEntry == docEntry)
                .Select(x => x.DocEntry).ToList();
            ProductionOrders po = (ProductionOrders)EBSU.GetBusinessObject(BoObjectTypes.oProductionOrders);
            po.GetByKey(docEntry);
            _productionOrdersService.UpdateStatusOwor(po, "R");
            _productionOrdersService.Update(EBSU, po);
            for (int i = 0; i < allSubWorkOrdersDocEntry.Count; i++)
            {
                po.GetByKey(allSubWorkOrdersDocEntry[i]);
                _productionOrdersService.UpdateStatusOwor(po, "R");
                _productionOrdersService.Update(EBSU, po);
            }
        }

        public void GetPurchaseOrderRequestMrpData(List<DocByQty> allDocNotFilter, DocLineStruct[] prq1StructList)
        {
            var watch = new System.Diagnostics.Stopwatch();

            watch.Start();
            Debug.WriteLine("GetPurchaseOrderRequestMrpData started");
            lock (allDocNotFilter)
            lock (allDocNotFilter)
                allDocNotFilter.AddRange(prq1StructList.Select(x => new DocByQty { docEntry = x.DocEntry + $".{x.LineNum}", docType = "PRQ1", reference = x.NumAtCard, date = x.ReqDate, groupType = 'R', whsCode = x.WhsCode, itemCode = x.ItemCode, qty = x.OpenQty }).ToList());

            watch.Stop();
            Debug.WriteLine("GetPurchaseOrderRequestMrpData  ended " + watch.ElapsedMilliseconds);
        }
        public void GetInventoryMrpData(List<DocByQty> allDocNotFilter,List<string> whsCodes)
        {
            using SapContext context = new SapContext(_appSettings.ConnectionStrings.EBSU_API);
            var watch = new System.Diagnostics.Stopwatch();

            watch.Start();
            Debug.WriteLine("GetInventoryMrpData started");
            lock (allDocNotFilter)
                allDocNotFilter.AddRange(context.Oibqs.Where(x => whsCodes.Contains(x.WhsCode)).Select(i => new DocByQty
                {
                    docEntry = "Inventory", qty = Convert.ToDecimal(i.OnHandQty), docType = "OIBQ", groupType = 'I',
                    whsCode = i.WhsCode, itemCode = i.ItemCode,
                    reference = context.Obins.FirstOrDefault(x => x.AbsEntry == i.BinAbs).BinCode
                }).ToList());
            watch.Stop();
            Debug.WriteLine("GetInventoryMrpData  ended "+ allDocNotFilter.Where(x=>x.groupType=='I').ToList().Count +" " + watch.ElapsedMilliseconds);
        }
        public void GetTransferOrderMrpData(List<DocByQty> allDocNotFilter,DateTime startDate, DateTime endDate, List<string> whsCodes)
        {
            var watch = new System.Diagnostics.Stopwatch();
            using SapContext context = new SapContext(_appSettings.ConnectionStrings.EBSU_API);
            watch.Start();
            Debug.WriteLine("GetTransferOrderMrpData started");
            lock (allDocNotFilter)
                allDocNotFilter.AddRange(context.Wtr1s.Where(x => whsCodes.Contains(x.FromWhsCod) && x.ShipDate <= endDate && x.ShipDate >= startDate && x.LineStatus == "O").Select(transfer => new DocByQty { docEntry = transfer.DocEntry + $".{transfer.LineNum}", qty = -Convert.ToDecimal(transfer.OpenQty), docType = "WTR1", date = transfer.ShipDate, groupType = 'D', reference = "FROM: " + transfer.WhsCode, whsCode = transfer.FromWhsCod, itemCode = transfer.ItemCode }).ToList());
            lock (allDocNotFilter)
                allDocNotFilter.AddRange(context.Wtr1s.Where(x => whsCodes.Contains(x.WhsCode) && x.ShipDate <= endDate && x.ShipDate >= startDate && x.LineStatus == "O").Select(transfer => new DocByQty { docEntry = transfer.DocEntry + $".{transfer.LineNum}", qty = Convert.ToDecimal(transfer.OpenQty), docType = "WTR1", date = transfer.ShipDate, groupType = 'S', reference = "TO: " + transfer.FromWhsCod, whsCode = transfer.WhsCode, itemCode = transfer.ItemCode }).ToList());
            watch.Stop();
            Debug.WriteLine("GetTransferOrderMrpData  ended " + watch.ElapsedMilliseconds);
        }
        public void GetTransferOrderRequestMrpData(List<DocByQty> allDocNotFilter, DateTime startDate, DateTime endDate, List<string> whsCodes)
        {
            var watch = new System.Diagnostics.Stopwatch();
            using SapContext context = new SapContext(_appSettings.ConnectionStrings.EBSU_API);
            watch.Start();
            Debug.WriteLine("GetTransferOrderMrpRequestData started");
            lock (allDocNotFilter)
                allDocNotFilter.AddRange(context.Wtq1s.Where(x => whsCodes.Contains(x.FromWhsCod) && x.ShipDate <= endDate && x.ShipDate >= startDate && x.LineStatus == "O").Select(transfer => new DocByQty { docEntry = transfer.DocEntry + $".{transfer.LineNum}", qty = -Convert.ToDecimal(transfer.OpenQty), docType = "WTQ1", date = transfer.ShipDate, groupType = 'R', reference = "TO: " + transfer.WhsCode, whsCode = transfer.FromWhsCod, itemCode = transfer.ItemCode }).ToList());
            lock (allDocNotFilter)
                allDocNotFilter.AddRange(context.Wtq1s.Where(x => whsCodes.Contains(x.WhsCode) && x.ShipDate <= endDate && x.ShipDate >= startDate && x.LineStatus == "O").Select(transfer => new DocByQty { docEntry = transfer.DocEntry + $".{transfer.LineNum}", qty = Convert.ToDecimal(transfer.OpenQty), docType = "WTQ1", date = transfer.ShipDate, groupType = 'R', reference = "FROM: " + transfer.FromWhsCod, whsCode = transfer.WhsCode, itemCode = transfer.ItemCode }).ToList());
            watch.Stop();
            Debug.WriteLine("GetTransferOrderMrpData  ended " + watch.ElapsedMilliseconds);
        }
        public void GetPurchaseOrderMrpData(List<DocByQty> allDocNotFilter, DocLineStruct[] por1StructList)
        {
            var watch = new System.Diagnostics.Stopwatch();

            watch.Start();
            Debug.WriteLine("GetPurchaseOrderMrpData started");
            lock (allDocNotFilter)
                allDocNotFilter.AddRange(por1StructList.Select(x => new DocByQty { docEntry = x.DocEntry + $".{x.LineNum}", docType = "POR1", reference = x.NumAtCard, date = x.ShipDate, groupType = 'S', whsCode = x.WhsCode, itemCode = x.ItemCode,qty=x.OpenQty }).ToList());
            watch.Stop();
            Debug.WriteLine("GetPurchaseOrderMrpData ended " + watch.ElapsedMilliseconds);
        }

        public void GetWorkOrderMrpData(List<DocByQty> allDocNotFilter,DateTime startDate, DateTime endDate, List<string> whsCodes)
        {
            var watch = new System.Diagnostics.Stopwatch();
            using SapContext context = new SapContext(_appSettings.ConnectionStrings.EBSU_API);
            watch.Start();
            Debug.WriteLine("GetWorkOrderMrpData started");
            var owors = context.Owors.Where(x => whsCodes.Contains(x.Warehouse)).ToList();
            lock (allDocNotFilter)
            {
                allDocNotFilter.AddRange(owors.Where(x => x.DueDate <= endDate && x.DueDate >= startDate && (x.Status != "L" || x.Status != "C")).Select(x => new DocByQty { docEntry = x.DocEntry + "", qty = Convert.ToDecimal(x.PlannedQty), docType = "OWOR", date = x.DueDate, groupType = 'S', whsCode = x.Warehouse, itemCode = x.ItemCode }).ToList());
                allDocNotFilter.AddRange(context.Wor1s.Where(x => whsCodes.Contains(x.WareHouse) && x.StartDate <= endDate && x.StartDate >= startDate && x.ItemType == 4 && x.Status != "C").Select(x => new DocByQty { docEntry = x.DocEntry + $".{x.VisOrder}", qty = -Convert.ToDecimal(x.PlannedQty), reference = context.Owors.First(y => y.DocEntry == x.DocEntry).UWorkOrderRef, docType = "WOR1", date = x.StartDate, groupType = 'D', whsCode = x.WareHouse, itemCode = x.ItemCode }).ToList());
            }
            watch.Stop();
            Debug.WriteLine("GetWorkOrderMrpData ended "+watch.ElapsedMilliseconds);
        }

        internal void InsertBomInList(TreeNode<Itt1TreeChild> node, List<DocByQty> BomDocQty, string itemCode, decimal qty, DocLineStruct originalLine, int dept)
        {

            var bom = node.Children;
            if (!bom.Any())
                return;
            for(int i=0;i<bom.Count;i++)
            {
                BomDocQty.Add(new DocByQty { docEntry = string.Concat(originalLine.DocEntry,$"({originalLine.LineNum})"), reference = originalLine.NumAtCard, qty = -bom[i].Value.Quantity * qty, docType = "RDR1", date = originalLine.ShipDate, groupType = 'D', whsCode = originalLine.WhsCode, itemCode = bom[i].Value.ItemCode });
                InsertBomInList(bom[i], BomDocQty, bom[i].Value.ItemCode, bom[i].Value.Quantity * qty, originalLine, dept + 1);
            }
        }
        public void GetBomMrpData(List<DocByQty> allDocNotFilter,List<DocLineStruct> sellsOrderLineDemands)
        {
            var watch = new System.Diagnostics.Stopwatch();

            watch.Start();
            Debug.WriteLine("GetBOMMrpData started");
            List<DocByQty> bomDocByQties = new List<DocByQty>();
            for (int i = 0; i < sellsOrderLineDemands.Count; i++)
            {
                var current = sellsOrderLineDemands[i];
                var bom = _inMemoryDao.GetItt1TreeWithFather(current.ItemCode);
                if (bom != null)
                {
                    for (int j = 0; j < bom.Count; j++)
                    {
                        bomDocByQties.Add(new DocByQty { docEntry = string.Concat(current.DocEntry, $"({current.LineNum})"), reference = current.NumAtCard, qty = -bom[j].Quantity * current.OpenQty, docType = "RDR1", date = current.ShipDate, groupType = 'D', whsCode = current.WhsCode, itemCode = bom[j].ItemCode });
                    }
                }
                    
                    //InsertBomInList(bom, bomDocByQties, sellsOrderLineDemands[i].ItemCode, Convert.ToDouble(sellsOrderLineDemands[i].Quantity), sellsOrderLineDemands[i], 1);
            }
            lock (allDocNotFilter)
                allDocNotFilter.AddRange(bomDocByQties);
            watch.Stop();
            Debug.WriteLine("GetBOMMrpData ended " + watch.ElapsedMilliseconds);

        }
        public void GetSellOrderMrpData(List<DocByQty> allDocNotFilter, DocLineStruct[] sellsOrderLineDemands)
        {
            var watch = new System.Diagnostics.Stopwatch();

            watch.Start();
            Debug.WriteLine("GetSellOrderMrpData started");
            lock (allDocNotFilter)
                allDocNotFilter.AddRange( sellsOrderLineDemands.Select(x => new DocByQty { docEntry = string.Concat(x.DocEntry,$".{x.LineNum}"), qty = -x.Quantity, docType = "RDR1", date = x.ShipDate, groupType = 'D', reference = x.NumAtCard, whsCode = x.WhsCode, itemCode = x.ItemCode }).ToList());
            watch.Stop();
            Debug.WriteLine("GetSellOrderMrpData ended " + watch.ElapsedMilliseconds);
        }
        public List<DocByQty> GetMrpData(DateTime startDate, DateTime endDate, List<string> whsCodes)
        {
            var watch = new System.Diagnostics.Stopwatch();

            watch.Start();
            List<DocByQty> allDocNotFilter = new List<DocByQty>();
            DocLineStruct[] sellsOrderLineDemands = _inMemoryDao.GetOpenRdr1().Where(x =>
                whsCodes.Contains(x.WhsCode) && x.ShipDate <= endDate && x.ShipDate >= startDate &&
                x.LineStatus == "O").ToArray();
            DocLineStruct[] purchaseOrderRequestLine = _inMemoryDao.GetOpenPrq1().Where(x =>
                whsCodes.Contains(x.WhsCode) && x.ReqDate <= endDate && x.ReqDate >= startDate).ToArray();
            List<Task> tasks = new List<Task>();
            DocLineStruct[] locationsRdr1 = (DocLineStruct[])sellsOrderLineDemands.Clone();


            var numberOfBomTask = 1;
            if(locationsRdr1.Length>400)
                 numberOfBomTask = 4;
            if (locationsRdr1.Length > 1000)
                numberOfBomTask = 10;

            var partialRdr1ListLength = locationsRdr1.Length / numberOfBomTask;

            while (locationsRdr1.Any())
            {
                List<DocLineStruct> partialRdr1List = (locationsRdr1.Take(partialRdr1ListLength).ToList());
                tasks.Add(Task.Factory.StartNew(() => GetBomMrpData(allDocNotFilter, partialRdr1List)));
                locationsRdr1 = locationsRdr1.Skip(partialRdr1ListLength).ToArray();
            }
            DocLineStruct[] locationsPor1 = _inMemoryDao.GetOpenPor1().Where(x =>
                whsCodes.Contains(x.WhsCode) && x.ShipDate <= endDate && x.ShipDate >= startDate &&
                x.LineStatus == "O").ToArray();

            var numberOfPor1Task = 1;
            if(locationsPor1.Length>400)
                numberOfPor1Task = 2;
            if (locationsPor1.Length > 1000)
                numberOfPor1Task = 4;

            var partialPor1ListLength = locationsPor1.Length / numberOfPor1Task;

            while (locationsPor1.Any())
            {
                DocLineStruct[] partialpPor1List = (locationsPor1.Take(partialPor1ListLength).ToArray());
                tasks.Add(Task.Factory.StartNew(() => GetPurchaseOrderMrpData(allDocNotFilter, partialpPor1List)));
                locationsPor1 = locationsPor1.Skip(partialPor1ListLength).ToArray();
            }

            //tasks.Add(Task.Factory.StartNew(() => GetPurchaseOrderMrpData(allDocNotFilter, startDate, endDate, whsCodes)));


            tasks.Add(Task.Factory.StartNew(() => GetWorkOrderMrpData(allDocNotFilter,startDate, endDate, whsCodes)));
            tasks.Add(Task.Factory.StartNew(() => GetSellOrderMrpData(allDocNotFilter,sellsOrderLineDemands)));
            tasks.Add(Task.Factory.StartNew(() => GetTransferOrderMrpData(allDocNotFilter,startDate, endDate, whsCodes)));
            tasks.Add(Task.Factory.StartNew(() => GetTransferOrderRequestMrpData(allDocNotFilter, startDate, endDate, whsCodes)));
            tasks.Add(Task.Factory.StartNew(() => GetInventoryMrpData(allDocNotFilter,whsCodes)));
            tasks.Add(Task.Factory.StartNew(() => GetPurchaseOrderRequestMrpData(allDocNotFilter, purchaseOrderRequestLine)));

            Task.WaitAll(tasks.ToArray());

            watch.Stop();
            Debug.WriteLine("total time " + watch.ElapsedMilliseconds);
            Debug.WriteLine("total size " + allDocNotFilter.Count);
            return allDocNotFilter;
        }

        public void CompleteNesting(Company EBSU,int docEntry)
        {
            var po = _productionOrdersService.GetDoc(EBSU,docEntry);
            _productionOrdersService.UpdateStatusOwor(po,"C");
            _productionOrdersService.Update(EBSU,po);
        }
    }
}
