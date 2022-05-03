using EBSU_API.Services.SapDocServices.Interface;
using EBSUStandardLibrary.MDL.Login;
using EBSUStandardLibrary.MDL.SapModel.StockTransfers;
using SAPbobsCOM;

namespace EBSU_API.Services.SapDocServices.DocLinesServices
{
    public class StockTransferLineService: IStockTransferLineService
    {


        private StockTransferLineService()
        {
        }





        public void AddLine(StockTransfer stockTransfer, StockTransferLineModel line)
        {

            stockTransfer.Lines.Quantity = line.Quantity;
            stockTransfer.Lines.ItemCode = line.ItemCode;
            stockTransfer.Lines.WarehouseCode = line.WhsCode;
            stockTransfer.Lines.FromWarehouseCode = line.FromWhsCode;
            stockTransfer.Lines.UoMEntry = Convert.ToInt32(line.UomEntry);
         
            //From Which bin?
            if (line.FromBinAbsEntry > 0)
            {
                stockTransfer.Lines.BinAllocations.BinActionType = SAPbobsCOM.BinActionTypeEnum.batFromWarehouse;
                stockTransfer.Lines.BinAllocations.BinAbsEntry = line.FromBinAbsEntry;
                stockTransfer.Lines.BinAllocations.Quantity = line.Quantity;
                stockTransfer.Lines.BinAllocations.AllowNegativeQuantity = SAPbobsCOM.BoYesNoEnum.tNO;
                stockTransfer.Lines.BinAllocations.Add();
            }
            //To which bin?
            if (line.ToBinAbsEntry > 0)
            {
                stockTransfer.Lines.BinAllocations.BinActionType = SAPbobsCOM.BinActionTypeEnum.batToWarehouse;
                stockTransfer.Lines.BinAllocations.BinAbsEntry = line.ToBinAbsEntry;
                stockTransfer.Lines.BinAllocations.Quantity = line.Quantity;
                string uRef = "UserRef:" + line.UReference;
                stockTransfer.Lines.UserFields.Fields.Item("U_Reference").Value = uRef.Substring(0, uRef.Length > 75 ? 75 : uRef.Length);
            }
            stockTransfer.Lines.Add();

        }
        public void AddLinesToDocument(StockTransfer doc, List<StockTransferLineModel> docLines)
        {
            doc.Lines.SetCurrentLine(0);

            if (doc.Lines.ItemCode != "")
            {
                doc.Lines.SetCurrentLine(doc.Lines.Count - 1);
                doc.Lines.Add();
            }


            foreach (var line in docLines)
            {
                AddLine(doc, line);
            }
        }

        public void UpdateLines(StockTransfer doc, List<StockTransferLineModel> lines)
        {
            foreach (var line in lines)
            {

                UpdateLine(doc, line);
            }
        }
        public void UpdateLine(StockTransfer doc, StockTransferLineModel line)//line must have visorder set
        {
            doc.Lines.SetCurrentLine(line.VisOrder);
            if (line.WhsCode != null)
                doc.Lines.WarehouseCode = line.WhsCode;
            if (line.WhsCode != null)
                doc.Lines.FromWarehouseCode = line.FromWhsCode;
            if (line.UomEntry != null)
                doc.Lines.UoMEntry = Convert.ToInt32(line.UomEntry);
            doc.Lines.Quantity = line.Quantity;
        }

        public void RemoveLinesOfDocument(StockTransfer doc, List<StockTransferLineModel> lines)
        {
            foreach (var line in lines)
            {

                RemoveLine(doc, line);
            }
        }

        public void RemoveLine(StockTransfer doc, StockTransferLineModel line)
        {
            doc.Lines.SetCurrentLine(line.VisOrder);
            doc.Lines.Delete();
        }
    }
}

