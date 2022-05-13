using EBSUStandardLibrary.MDL.DataStructure;
using EBSUStandardLibrary.MDL.PurchaseOrderEntities;
using EBSUStandardLibrary.MDL.StockTransferEntities;
using SAPbobsCOM;

namespace EBSU_API.Services.Interface
{
    public interface ITransferAndroidService
    {
        bool InsertStockTranfer(Company company, StockTransferDTO transfer);
        bool IsBinEmpty(Company EBSU, string binCode);
        List<ItemDTO> GetAllItems(Company EBSU);
        bool InventoryGenEntry(Company EBSU, InventoryEntryExitDTO inputDTO);
        bool PoGoodReceipt(Company company, PoHeaderDTO inputDTO);
        bool InventoryGenExit(Company EBSU, InventoryEntryExitDTO inputDTO);
        int GetDefaultBinOfWhs(Company EBSU, string whsCode);
        bool IsBin(Company EBSU, string binCode);
        List<GenericQuantityDTO> GetQuantityByGeneric(Company EBSU, string code);
        List<GenericQuantityDTO> GetBinsForItem(Company EBSU, string code);
        List<BinDTO> GetAllBins(Company EBSU);
        string GetPoLastActionByItem(Company EBSU, string baseAbsEnt, string itemCode);
        int GetQTYinBinForItem(Company EBSU, string itemCode, string binCode);
        List<GenericQuantityDTO> GetItemsForBin(Company EBSU, string code);
        BinDTO GetBinDTO(Company EBSU, string binCode);
        ItemDTO GetItemDTO(Company EBSU, string itemCode);
        List<string> GetAllBinCodes(Company EBSU);
        List<UomDTO> GetUoms(Company EBSU, string itemCode, string defaultUomType = "I");
        string GetLastUserRef(Company EBSU, string itemCode, string binCode);
        List<PoHeaderDTO> GetPurchaseOrders(Company EBSU, int lastNbDays, string whsCode);
        PoHeaderDTO GetFullPurchaseOrder(Company EBSU, int docEntry);
        int GetPoByNumAtCard(Company EBSU, string search);
        string GetSlpName(Company EBSU, int slpCode);
        void InsertScanEntry(ScanEntry entry);
        List<ScanEntry> GetScanEntriesForBin(string binCode);
        List<ScanEntry> GetScanEntriesForItem(string itemCode);

    }
}
