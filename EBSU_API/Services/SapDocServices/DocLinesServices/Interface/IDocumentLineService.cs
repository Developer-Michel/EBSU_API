using EBSUStandardLibrary.MDL.SapModel;
using SAPbobsCOM;

namespace EBSU_API.Services.SapDocServices.Interface
{
    public interface IDocumentLineService
    {
        void AddQtyToDocGoodReceiptLine(Documents doc, Documents goodReceipt, DocumentLineModel line);
        void AddQtyToAllDocGoodReceiptLine(Documents doc, Documents goodReceipt, List<DocumentLineModel> lines);
        void AddLine(Documents doc, DocumentLineModel line);
        void AddLinesToDocument(Documents doc, List<DocumentLineModel> docLines);
        void UpdateLines(Documents doc, List<DocumentLineModel> lines);
        void UpdateLine(Documents doc, DocumentLineModel line);
        void RemoveLinesOfDocument(Documents doc, List<DocumentLineModel> lines);
        void RemoveLine(Documents doc, DocumentLineModel line);
        void AddQtyToExistingLine(Documents doc, DocumentLineModel docLine, double qty, int visOrder);

        void AddOrUpdateLinesForGoodReceiptType(DocumentModel doc, Documents originalDoc, Documents draftDoc,
            List<DocumentLineModel> existingLines);

    }
}
