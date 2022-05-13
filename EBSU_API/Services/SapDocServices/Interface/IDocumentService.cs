using EBSUStandardLibrary.MDL.Login;
using EBSUStandardLibrary.MDL.SapModel;
using SAPbobsCOM;

namespace EBSU_API.Services.SapDocServices.Interface
{
    public interface IDocumentService
    {
        Documents GetDoc(Company EBSU, BoObjectTypes docType, int docEntry);

        int CreateDoc(Company EBSU, DocumentModel docDTO,
            BoObjectTypes boObjectType = BoObjectTypes.oSalesTaxAuthoritiesTypes);

        //void SetUpDocumentsHeader(Documents doc, DocumentModel docDto);
        void PendingApproval(Company EBSU, DocumentModel docDto);
        void AddItemQtyOfDocInReceiptWithLine(Documents doc, Documents receiptNote, int lineNum, double quantity);
        void AddItemQtyOfDocInReceipt(Documents doc, Documents receiptNote, string itemCode, double qty, int userId);
        void ChangeDate(Documents doc, DateTime date);
        void Update(Company EBSU, Documents doc);
        int Add(Company EBSU, SAPbobsCOM.Documents doc);
        bool SetLineToSpecificItemCode(Documents doc, string itemCode);
        void UpdateDocStatus(Company EBSU,DocumentModel docDto);
        int SaveDraftToDocuments(Company EBSU, int docEntry);
        int GoodReceiptPo(Company EBSU, DocumentModel doc, UserDto user);
        int CreateDraftDocForDeliveryNote(Company EBSU, DocumentModel doc);
        void AddQtyToDeliveryDraftDoc(Company EBSU, DocumentModel doc);
        void GenEntry(Company EBSU, DocumentModel doc, UserDto user);
        void GenExit(Company EBSU, DocumentModel doc, UserDto user);
        void UpdateLinesOfDoc(Company EBSU, DocumentModel docDto);
        void RemoveLinesOfDoc(Company EBSU, DocumentModel docDto);
        void AddLinesToDoc(Company EBSU, DocumentModel doc);
    }
}
