using EBSUStandardLibrary.MDL.FloorFeedBack;
using EBSUStandardLibrary.MDL.ProductionOrderEntities;
using EBSUStandardLibrary.MDL.SapModel;
using EBSUStandardLibrary.MDL.SapModel.ResourceHierarchy;
using SAPbobsCOM;

namespace EBSU_API.Services.SapDocServices.Interface
{
    public interface IProductionOrdersService
    {
        ProductionOrders GetDoc(Company EBSU, int docEntry);
        List<ProductionOrder>  GetReleasedProductionOrders(Company EBSU, string whsCode = "");

        void ChangeRoutingDocumentProductionOrder(Company EBSU, UpdateOworDto updateDoc,
            double? resourceConversionMult = null);

        int GenerateWorkOrdersFromNothing(Company EBSU, ProductionOrdersModel doc);

        void GenerateWorkOrdersFromOrdr(Company EBSU, int docEntry);
        List<StageDTO> GetExpectedNewRoutingProductionOrder(Company EBSU, int docEntry, DateTime date, char TypeOfRouting = 'S');

        int Add(Company EBSU, ProductionOrders po);

        void Update(Company EBSU, ProductionOrders po);
        void UpdateStatusOwor(ProductionOrders po, string status);

        void AddReleaseQty(Company EBSU, AddProductionQtyDto doc);

        void UpdateDate(Company EBSU, UpdateOworDto updateDoc);

        void AddReleaseQtyToOworLinesReceipt(Company EBSU, ProductionOrders po, SAPbobsCOM.Documents ReceiptProd,
            double qty);

        void PopulateOworWithGivenResourceAndItem(ProductionOrders po, IList<ProductionOrdersLineModel> lines,
            Dictionary<string, List<ProductionOrdersLineModel>> ressourceByStageName,
            Dictionary<int, string> nameByStageId);

        void UpdateResourceStatus(Company EBSU, ProductionOrdersLineModel poLine);

        void UpdateResourceDate(Company EBSU, ProductionOrdersLineModel doc);

        void SetUpStartDateForWardFromGivenResourceAndDateForDoc(Company EBSU, ProductionOrders po,
            Dictionary<int, short?> offSetDaysByStageId, string resource,
            DateTime startDate /*, ProductionOrders tempPo*/);

        DateTime GetEndDateFromStartDateForGivenLine(ProductionOrders po, DateTime startDate);

        public void SetUpStartDateFowardRoutingDate(Company EBSU, ProductionOrders po, DateTime startDate);
        void SetUpEndDateBackwardRoutingDate(Company EBSU, ProductionOrders po, DateTime endDate);
    }
}
