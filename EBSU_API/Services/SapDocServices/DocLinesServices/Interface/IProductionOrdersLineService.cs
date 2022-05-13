using EBSUStandardLibrary.MDL.SapModel;
using SAPbobsCOM;

namespace EBSU_API.Services.SapDocServices.DocLinesServices.Interface
{
    public interface IProductionOrdersLineService
    {
        void AddReleaseQtyToResourceLinesReceipt(ProductionOrders po, SAPbobsCOM.Documents ReceiptExit, double qty);
        void AddProductionOrderLine(ProductionOrders productionOrdersLine, ProductionOrdersLineModel docDto);

        Dictionary<string, List<ProductionOrdersLineModel>> GetResourceByStageOfRouting(Company EBSU, string routingNum);
        void FindLineByItemCode(ProductionOrders po, string itemCode, int stageId);
        bool GoToResource(ProductionOrders po, string resCode);
        void BackFlushItemsOfStage(Company EBSU, ProductionOrders po, SAPbobsCOM.Documents ReceiptExit, double qty);
        List<ProductionOrdersLineModel> GetProductionOrderLineByDocEntry(Company EBSU, int docEntry);
        IList<ProductionOrdersLineModel> DeleteAllLineOfOworAndSavingItems(ProductionOrders po);
        void UpdateItemsRowStatusOfStage(ProductionOrders po, int stageId, string status);
        void ChangeOffSetDaysOfStage(ProductionOrders po, int stageId, short? offSetDays);
        void AffectChangesToStages(string routingNum, ProductionOrders po);
        void UpdateStatusOfStage(int docEntry, int stageId, string status);
        bool GoToNextResource(ProductionOrders po, string currentResource = "");
        void GoToFirstResourceOfGivenStage(ProductionOrders po, int stageId);
        Dictionary<int, string> GetStageNameByStageId(ProductionOrders_Stages stages);


    }
}
