using EBSUStandardLibrary.MDL.FloorFeedBack;
using EBSUStandardLibrary.Models.SapModelsStruct;
using SAPbobsCOM;

namespace EBSU_API.Services.Interface
{
    public interface IFloorFeedBackService
    {
        void AddOporReleaseQtyForSaw(Company EBSU, AddProductionQtyDto doc);
        int CreateWorkOrderAfterNestingCreation(Company EBSU, GenerateProductionOrdersDto generateDto);
        void CreateSawNesting(Company EBSU, GenerateNestingDTO dto);
        void ReleaseNesting(Company EBSU, int docEntry);
        void GetPurchaseOrderRequestMrpData(List<DocByQty> allDocNotFilter, DocLineStruct[] prq1StructList);
        void GetInventoryMrpData(List<DocByQty> allDocNotFilter, List<string> whsCodes);

        void GetTransferOrderMrpData(List<DocByQty> allDocNotFilter, DateTime startDate, DateTime endDate,
            List<string> whsCodes);

        void GetTransferOrderRequestMrpData(List<DocByQty> allDocNotFilter, DateTime startDate, DateTime endDate,
            List<string> whsCodes);

        void GetPurchaseOrderMrpData(List<DocByQty> allDocNotFilter, DocLineStruct[] por1StructList);

        void GetWorkOrderMrpData(List<DocByQty> allDocNotFilter, DateTime startDate, DateTime endDate,
            List<string> whsCodes);

        void GetBomMrpData(List<DocByQty> allDocNotFilter, List<DocLineStruct> sellsOrderLineDemands);
        void GetSellOrderMrpData(List<DocByQty> allDocNotFilter, DocLineStruct[] sellsOrderLineDemands);
        List<DocByQty> GetMrpData(DateTime startDate, DateTime endDate, List<string> whsCodes);
        void CompleteNesting(Company EBSU, int docEntry);
    }
}
