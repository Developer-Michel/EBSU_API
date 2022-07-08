using EBSUStandardLibrary.MDL.SapModel.StockTransfers;
using SAPbobsCOM;

namespace EBSU_API.Services.SapDocServices.Interface
{
    public interface IStockTransferLineService
    {
        void RemoveLine(StockTransfer doc, StockTransferLineModel line);
        void RemoveLinesOfDocument(StockTransfer doc, List<StockTransferLineModel> lines);
        void UpdateLine(StockTransfer doc, StockTransferLineModel line);
        void UpdateLines(StockTransfer doc, List<StockTransferLineModel> lines);
        void AddLines(StockTransfer doc, List<StockTransferLineModel> docLines);
        void AddLine(StockTransfer doc, StockTransferLineModel line);
        void AddOrUpdateLines(StockTransferModel docDto, StockTransfer originalDoc, StockTransfer draftDoc);
    }
}
