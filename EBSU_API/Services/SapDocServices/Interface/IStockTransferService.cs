using EBSUStandardLibrary.MDL.Login;
using EBSUStandardLibrary.MDL.SapModel.StockTransfers;
using SAPbobsCOM;

namespace EBSU_API.Services.SapDocServices.Interface
{
    public interface IStockTransferService
    {

        int CreateDoc(Company EBSU, StockTransferModel docDto, BoObjectTypes boObjectType = BoObjectTypes.oSalesTaxAuthoritiesTypes);

        void PendingApproval(Company EBSU,StockTransferModel docDto);
        void ChangeDate(Documents doc, DateTime date);
        void Update(Company EBSU, StockTransfer doc);
        int Add(Company EBSU, StockTransfer doc);
        void SetLineToSpecificItemCode(StockTransfer doc, string itemCode);
        void ChangeDocStatus(Company EBSU,StockTransferModel docDto);
        void UpdateLinesOfDoc(Company EBSU, StockTransferModel docDto);
        void RemoveLinesOfDoc(Company EBSU, StockTransferModel docDto);
        void AddLinesToDoc(Company EBSU, StockTransferModel docDto);
    }

}
