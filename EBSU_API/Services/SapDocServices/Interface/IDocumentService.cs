using EBSUStandardLibrary.MDL.Login;
using EBSUStandardLibrary.MDL.SapModel;
using EBSUStandardLibrary.Models.IdentityModels;
using SAPbobsCOM;

namespace EBSU_API.Services.SapDocServices.Interface
{
    public interface IDocumentService
    {
        Documents GetDoc( BoObjectTypes docType, int docEntry);

        int CreateDoc( DocumentModel docDTO,
            BoObjectTypes boObjectType = BoObjectTypes.oSalesTaxAuthoritiesTypes);

        //void SetUpDocumentsHeader(Documents doc, DocumentModel docDto);
        void PendingApproval(DocumentModel docDto);
        void AddItemQtyOfDocInReceiptWithLine(Documents doc, Documents receiptNote, int lineNum, double quantity);
        void AddItemQtyOfDocInReceipt(Documents doc, Documents receiptNote, string itemCode, double qty, int userId);
        void ChangeDate(Documents doc, DateTime date);
        void Update(Documents doc);
        int Add(SAPbobsCOM.Documents doc);
        bool SetLineToSpecificItemCode(Documents doc, string itemCode);
        void UpdateDocStatus(DocumentModel docDto);
        int SaveDraftToDocuments(int docEntry);
        int GoodReceiptPo(DocumentModel doc, AppUser user);
        int CreateDraftDocForDeliveryNote(DocumentModel doc);
        int CreateDocForPurchaseDeliveryNote(DocumentModel doc);
        void AddQtyToDeliveryDraftDoc(DocumentModel doc);
        void GenEntry(DocumentModel doc, UserDto user);
        void GenExit( DocumentModel doc, UserDto user);
        void UpdateLinesOfDoc( DocumentModel docDto);
        void RemoveLinesOfDoc( DocumentModel docDto);
        void AddLinesToDoc( DocumentModel doc);
    }
}
