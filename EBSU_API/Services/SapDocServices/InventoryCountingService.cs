using EBSU_API.Services.SapDocServices.Interface;
using EBSUStandardLibrary.MDL.SapModel;
using EBSUStandardLibrary.MDL.SapModel.InventoryCounting;
using EBSUStandardLibrary.Models;
using EBSUStandardLibrary.Services.SapReadServices.Item.Interface;
using SAPbobsCOM;

namespace EBSU_API.Services.SapDocServices
{

    public class InventoryCountingService : IInventoryCountingService
    {
        private readonly SapContext _context;
        private readonly Company EBSU;
        private InventoryCountingsService inventorySapService;
        private IUgp1Service _ugp1Service;


        public InventoryCountingService(Services.Interface.ICompanyService companyService, SapContext context,IUgp1Service ugp1Service )
        {

            _context = context;
            EBSU = companyService.GetCompany();
            SAPbobsCOM.CompanyService sapService = EBSU.GetCompanyService();
            inventorySapService = (InventoryCountingsService)sapService.GetBusinessService(SAPbobsCOM.ServiceTypes.InventoryCountingsService);
            _ugp1Service = ugp1Service;
        }
        private void Update(InventoryCounting doc)
        {
            inventorySapService.Update(doc);
        }
        private InventoryCounting GetInventoryCounting(int docEntry)
        {
            
            InventoryCountingParams inventorySapParams = (InventoryCountingParams)inventorySapService.GetDataInterface(SAPbobsCOM.InventoryCountingsServiceDataInterfaces.icsInventoryCountingParams);
            inventorySapParams.DocumentEntry = docEntry;
            return inventorySapService.Get(inventorySapParams);
        }
        public void AddInventoryCountingLine(InventoryCountingModel dto)
        {
            InventoryCounting doc = GetInventoryCounting(dto.DocEntry);
            foreach(var dtoLine in dto.InventoryCountingLines)
            {
                doc.InventoryCountingLines.Add();
                var line = doc.InventoryCountingLines.Item(doc.InventoryCountingLines.Count - 1);
                line.CountedQuantity = dtoLine.CountedQuantity;
                line.BinEntry= dtoLine.BinEntry;
                line.WarehouseCode= dtoLine.WhsCode;
                line.ItemCode = dtoLine.ItemCode;
                line.Counted = BoYesNoEnum.tYES;
            }
            Update(doc);

        }

        public void UpdateInventoryCountingLine(InventoryCountingModel dto)
        {
            InventoryCounting doc = GetInventoryCounting(dto.DocEntry);

            foreach (var dtoLine in dto.InventoryCountingLines)
            { 
                var line = doc.InventoryCountingLines.Item(dtoLine.LineNum-1); 
                line.CountedQuantity = dtoLine.CountedQuantity;
            line.Counted = BoYesNoEnum.tYES;
            }
            Update(doc);
        }

        public void CloseDocumentForCounter(InventoryCountingModel dto)
        {
            InventoryCounting doc = GetInventoryCounting(dto.DocEntry);
            doc.UserFields.Item("U_CounterDocStatus").Value="C";
            Update(doc);
        }

        public void UpdateCounterOfDoc(InventoryCountingModel dto)
        {

            InventoryCounting doc = GetInventoryCounting(dto.DocEntry);
            doc.UserFields.Item("U_CounterID").Value = dto.CounterId;
            doc.UserFields.Item("U_CounterName").Value = dto.CounterName;
            Update(doc);
        }

        public int CreateDocument(InventoryCountingModel dto)
        {
            SAPbobsCOM.InventoryCounting doc = (InventoryCounting)inventorySapService.GetDataInterface(SAPbobsCOM.InventoryCountingsServiceDataInterfaces.icsInventoryCounting);
            doc.UserFields.Item("U_CounterID").Value = dto.CounterId;
            doc.UserFields.Item("U_CounterName").Value = dto.CounterName;
            doc.CountDate = DateTime.Now;
            SAPbobsCOM.InventoryCountingLines lines = doc.InventoryCountingLines;
            var allBinsCode = dto.InventoryCountingLines.Select(x => x.BinEntry).OrderBy(x => x);
            var existingAlloc = _context.Oibqs.Where(x => x.OnHandQty != 0 && allBinsCode.Contains(x.BinAbs));
            List<BinAllocation> binAlloc = new List<BinAllocation>();
            foreach (var binAbs in allBinsCode)
            {
                var currentBinSelectedAlloction = existingAlloc.Where(x => x.BinAbs == binAbs).ToList();
                if (currentBinSelectedAlloction.Any())
                {
                    currentBinSelectedAlloction.ForEach(x=>binAlloc.Add( new BinAllocation(){BinAbsEntry = x.BinAbs,ItemCode = x.ItemCode,Quantity = Convert.ToDouble(x.OnHandQty)}));
                }
                else
                {
                    binAlloc.Add(new BinAllocation(){BinAbsEntry = binAbs,ItemCode = "void",Quantity = 0});
                }
            }

            binAlloc.OrderBy(x => x.BinAbsEntry);
            for (int i = 0; i < binAlloc.Count; i++)
            {
                SAPbobsCOM.InventoryCountingLine line = lines.Add();
                line.BinEntry = binAlloc[i].BinAbsEntry;
                line.ItemCode = binAlloc[i].ItemCode;


            }

            SAPbobsCOM.InventoryCountingParams oICP = inventorySapService.Add(doc);
            return oICP.DocumentEntry;

        }
    }
}
