using EBSU_API.Services.SapDocServices.Interface;
using EBSUStandardLibrary.MDL.SapModel;

using System.Diagnostics;
using SAPbobsCOM;

namespace EBSU_API.Services.SapDocServices.SapDocLinesServices
{
    internal class DocumentLineService:IDocumentLineService
    {


        public DocumentLineService()
        {
        }



        public void AddQtyToDocGoodReceiptLine(Documents doc, Documents goodReceipt, DocumentLineModel line)
        {
            goodReceipt.Lines.SetCurrentLine(0);
            if (!string.IsNullOrEmpty(goodReceipt.Lines.ItemCode))
            {
                goodReceipt.Lines.SetCurrentLine(goodReceipt.Lines.Count - 1);
                goodReceipt.Lines.Add();
            }
            goodReceipt.Lines.ItemCode = doc.Lines.ItemCode;
            goodReceipt.Lines.Quantity = line.Quantity;
            goodReceipt.Lines.BaseType = int.Parse(doc.DocObjectCodeEx);
            goodReceipt.Lines.BaseEntry = doc.DocEntry;
            goodReceipt.Lines.TransactionType = SAPbobsCOM.BoTransactionTypeEnum.botrntComplete;
            goodReceipt.Lines.BaseLine = doc.Lines.LineNum;
            if (line.BinAllocations != null)
            {
                for (int i = 0; i < line.BinAllocations.Count; i++)
                {
                    doc.Lines.BinAllocations.SetCurrentLine(i);
                    doc.Lines.BinAllocations.Quantity = line.BinAllocations[i].Quantity;
                    doc.Lines.BinAllocations.BinAbsEntry = line.BinAllocations[i].BinAbsEntry;
                }

            }


        }

        public void AddQtyToAllDocGoodReceiptLine(Documents doc, Documents goodReceipt,List<DocumentLineModel> lines)
        {

            foreach (var line in lines)
            {
                doc.Lines.SetCurrentLine(line.VisOrder);
                AddQtyToDocGoodReceiptLine(doc, goodReceipt, line);
            }
        }
        public void AddLine(Documents doc, DocumentLineModel line)
        {
            if (!string.IsNullOrEmpty(doc.Lines.ItemCode))
            {
                doc.Lines.SetCurrentLine(doc.Lines.Count - 1);
                doc.Lines.Add();
            }
            doc.Lines.WarehouseCode = line.Warehouse;
            doc.Lines.Quantity = line.Quantity;
            doc.Lines.ItemCode = line.ItemCode;
            doc.Lines.UoMEntry = Convert.ToInt32(line.UomEntry);
            if(line.LineVendor!=null)
                doc.Lines.LineVendor = line.LineVendor;
            
            if(line.Rate!=null)
                doc.Lines.Rate = Convert.ToDouble(line.Rate);
            
            if (line.BinAllocations != null)
            {
                for (int i = 0; i < line.BinAllocations.Count; i++)
                {
                    doc.Lines.BinAllocations.BinAbsEntry = line.BinAllocations[i].BinAbsEntry;
                    doc.Lines.BinAllocations.Quantity = line.BinAllocations[i].Quantity;
                    doc.Lines.BinAllocations.Add();
                }

            }

        }
        public void AddLinesToDocument(Documents doc, List<DocumentLineModel> docLines)
        {
            foreach (var line in docLines)
            {
                AddLine(doc, line);
            }
        }

        public void UpdateLines(Documents doc, List<DocumentLineModel> lines)
        {
            foreach (var line in lines)
            {
               
                UpdateLine(doc, line);
            }
        }
        public void UpdateLine(Documents doc, DocumentLineModel line)//line must have visorder set
        {
            doc.Lines.SetCurrentLine(line.VisOrder);
            if (line.Warehouse!=null)
                doc.Lines.WarehouseCode = line.Warehouse;
            doc.Lines.Quantity = line.Quantity;
            if(line.UomEntry != doc.Lines.UoMEntry&&line.UomEntry!=null)
                doc.Lines.UoMEntry =Convert.ToInt32(line.UomEntry);
            if (line.BinAllocations != null)
            {
                for(int i = 0; i < line.BinAllocations.Count; i++)
                {
                    doc.Lines.BinAllocations.SetCurrentLine(i);
                    doc.Lines.BinAllocations.Quantity = line.BinAllocations[i].Quantity;
                    doc.Lines.BinAllocations.BinAbsEntry = line.BinAllocations[i].BinAbsEntry;
                }

            }
                
        }

        public void RemoveLinesOfDocument(Documents doc, List<DocumentLineModel> lines)
        {
            foreach (var line in lines)
            {

                RemoveLine(doc, line);
            }
        }

        public void RemoveLine(Documents doc, DocumentLineModel line)
        {
            doc.Lines.SetCurrentLine(line.VisOrder);
            doc.Lines.Delete();
        }

        public void AddQtyToExistingLine(Documents doc, DocumentLineModel docLine, double qty, int visOrder)
        {
            doc.Lines.SetCurrentLine(visOrder);
            docLine.Quantity += qty;
            if(docLine.BinAllocations!=null)
                docLine.BinAllocations[0].Quantity += qty;
            UpdateLine(doc, docLine);
        }
        public void AddOrUpdateLinesForGoodReceiptType(DocumentModel doc,Documents originalDoc, Documents draftDoc, List<DocumentLineModel> existingLines)
        {
            for (int i = 0; i < doc.Lines.Count; i++)
            {
                if (existingLines.Any(x => x.BaseLine == doc.Lines[i].VisOrder))
                {
                    var visOrder = existingLines.First(x => x.BaseLine == doc.Lines[i].VisOrder).VisOrder;
                    AddQtyToExistingLine(draftDoc, existingLines.First(x => x.BaseLine == doc.Lines[i].VisOrder),doc.Lines[i].Quantity, visOrder);
                    continue;
                }
                originalDoc.Lines.SetCurrentLine(doc.Lines[i].VisOrder);
                AddQtyToDocGoodReceiptLine(originalDoc, draftDoc, doc.Lines[i]);

            }

        }

    }
}
