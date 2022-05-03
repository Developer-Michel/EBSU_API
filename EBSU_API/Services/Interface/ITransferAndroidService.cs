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

    }
}
