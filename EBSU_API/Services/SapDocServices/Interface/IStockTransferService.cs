using EBSUStandardLibrary.MDL.Login;
using EBSUStandardLibrary.MDL.SapModel.StockTransfers;
using SAPbobsCOM;

namespace EBSU_API.Services.SapDocServices.Interface
{
    public interface IStockTransferService
    {
        void InsertStockTransfer(Company EBSU, StockTransferModel docDto, UserDto user);
        StockTransfer GetDoc(Company EBSU, BoObjectTypes docType, int docEntry);

        StockTransfer CreateDoc(Company EBSU, StockTransferModel docDto, BoObjectTypes boObjectType = BoObjectTypes.oSalesTaxAuthoritiesTypes);

        void PendingApproval(StockTransfer doc);
        void ChangeDate(Documents doc, DateTime date);
        void Update(Company EBSU, StockTransfer doc);
        int Add(Company EBSU, StockTransfer doc);
        void SetLineToSpecificItemCode(StockTransfer doc, string itemCode);
        void ChangeDocStatus(StockTransfer doc, char docStatus);
    }

}
