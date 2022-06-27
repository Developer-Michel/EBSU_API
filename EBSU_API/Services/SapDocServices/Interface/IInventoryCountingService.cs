using EBSUStandardLibrary.MDL.SapModel.InventoryCounting;

namespace EBSU_API.Services.SapDocServices.Interface
{
    public interface IInventoryCountingService
    {
        void AddInventoryCountingLine(InventoryCountingModel dto);
        void UpdateInventoryCountingLine(InventoryCountingModel dto);
        void CloseDocumentForCounter(InventoryCountingModel dto);
        void UpdateCounterOfDoc(InventoryCountingModel doc);
        int CreateDocument(InventoryCountingModel dto);
    }
}
