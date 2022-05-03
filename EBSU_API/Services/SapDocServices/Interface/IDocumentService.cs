using EBSUStandardLibrary.MDL.Login;
using EBSUStandardLibrary.MDL.SapModel;
using SAPbobsCOM;

namespace EBSU_API.Services.SapDocServices.Interface
{
    public interface IDocumentService
    {
        Documents GetDoc(Company EBSU, BoObjectTypes docType, int docEntry);

        Documents CreateDoc(Company EBSU, DocumentModel docDTO,
            BoObjectTypes boObjectType = BoObjectTypes.oSalesTaxAuthoritiesTypes);

        void PendingApproval(Documents doc);
        void AddItemQtyOfDocInReceiptWithLine(Documents doc, Documents receiptNote, int lineNum, double quantity);
        void AddItemQtyOfDocInReceipt(Documents doc, Documents receiptNote, string itemCode, double qty, int userId);
        void ChangeDate(Documents doc, DateTime date);
        void Update(Company EBSU, Documents doc);
        int Add(Company EBSU, SAPbobsCOM.Documents doc);
        bool SetLineToSpecificItemCode(Documents doc, string itemCode);
        void UpdateDocStatus(Documents doc, char docStatus);
        int SaveDraftToDocuments(Company EBSU, int docEntry);
        int GoodReceiptPo(Company EBSU, DocumentModel doc, UserDto user);
        int CreateDraftDocForDeliveryNote(Company EBSU, DocumentModel doc);
        void AddQtyToDeliveryDraftDoc(Company EBSU, DocumentModel doc);
        void GenEntry(Company EBSU, DocumentModel doc, UserDto user);
        void GenExit(Company EBSU, DocumentModel doc, UserDto user);


    }
}
