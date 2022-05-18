using EBSUStandardLibrary.MDL.FloorFeedBack;
using EBSUStandardLibrary.MDL.ProductionOrderEntities;
using EBSUStandardLibrary.MDL.SapModel;
using EBSUStandardLibrary.MDL.SapModel.ResourceHierarchy;
using SAPbobsCOM;

namespace EBSU_API.Services.SapDocServices.Interface
{
    public interface IProductionOrdersService
    {
        ProductionOrders GetDoc(int docEntry);
        List<ProductionOrder>  GetReleasedProductionOrders(string whsCode = "");

        void ChangeRoutingDocument( UpdateOworDto updateDoc,
            double? resourceConversionMult = null);

        int GenerateWorkOrdersFromNothing( ProductionOrdersModel doc);

        void GenerateWorkOrdersFromOrdr( int docEntry);
        List<StageDTO> GetExpectedNewRoutingProductionOrder( int docEntry, DateTime date, char TypeOfRouting = 'S');

        int Add(ProductionOrders po);

        void Update( ProductionOrders po);
        void UpdateStatusOwor(ProductionOrders po, string status);

        void AddReleaseQty(AddProductionQtyDto doc);

        void UpdateDate( UpdateOworDto updateDoc);

        void AddReleaseQtyToOworLinesReceipt( ProductionOrders po, SAPbobsCOM.Documents ReceiptProd,
            double qty);

        void PopulateOworWithGivenResourceAndItem(ProductionOrders po, IList<ProductionOrdersLineModel> lines,
            Dictionary<string, List<ProductionOrdersLineModel>> ressourceByStageName,
            Dictionary<int, string> nameByStageId);

        void UpdateResourceStatus( ProductionOrdersLineModel poLine);

        void UpdateResourceDate(ProductionOrdersLineModel doc);

        void SetUpStartDateForWardFromGivenResourceAndDateForDoc( ProductionOrders po,
            Dictionary<int, short?> offSetDaysByStageId, string resource,
            DateTime startDate /*, ProductionOrders tempPo*/);

        DateTime GetEndDateFromStartDateForGivenLine(ProductionOrders po, DateTime startDate);

        public void SetUpStartDateFowardRoutingDate( ProductionOrders po, DateTime startDate);
        void SetUpEndDateBackwardRoutingDate(ProductionOrders po, DateTime endDate);
    }
}
