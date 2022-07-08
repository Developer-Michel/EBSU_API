using EBSUStandardLibrary.MDL.Login;
using EBSUStandardLibrary.MDL.SapModel.StockTransfers;
using SAPbobsCOM;

namespace EBSU_API.Services.SapDocServices.Interface
{
    public interface IStockTransferService
    {

        int CreateDoc( StockTransferModel docDto, BoObjectTypes boObjectType = BoObjectTypes.oSalesTaxAuthoritiesTypes);

        void PendingApproval(StockTransferModel docDto);
        void ChangeDate(Documents doc, DateTime date);
        //void Update( StockTransfer doc);
        //int Add( StockTransfer doc);
        //void SetLineToSpecificItemCode(StockTransfer doc, string itemCode);
        void ChangeDocStatus(StockTransferModel docDto);
        void UpdateLinesOfDoc( StockTransferModel docDto);
        void RemoveLinesOfDoc( StockTransferModel docDto);
        void AddLinesToDoc( StockTransferModel docDto);
        int CreateStockTransferDraftDocForRequest(StockTransferModel doc);
        void AddQtyToStockTransferDraftDoc(StockTransferModel docDto);
    }

}
