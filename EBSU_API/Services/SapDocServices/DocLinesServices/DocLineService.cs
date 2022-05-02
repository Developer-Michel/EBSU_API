using EBSU_API.Models;
using Microsoft.Extensions.Configuration;
using SAPbobsCOM;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using EBSUStandardLibrary.MDL;
using EBSUStandardLibrary.MDL.DocModel;
using EBSUStandardLibrary.Utilities.Converter;

namespace EBSU_API.Services.SapDocServices.SapDocLinesServices
{
    public class DocLineService
    {


        private DocLineService()
        {
        }

        public static DocLineService Instance { get; } = new DocLineService();


        public void AddQtyToDocGoodReceiptLine(Documents doc, Documents goodReceipt, double qty)
        {
            goodReceipt.Lines.SetCurrentLine(0);
            if (!string.IsNullOrEmpty(goodReceipt.Lines.ItemCode))
            {
                goodReceipt.Lines.SetCurrentLine(goodReceipt.Lines.Count - 1);
                goodReceipt.Lines.Add();
            }
            goodReceipt.Lines.ItemCode = doc.Lines.ItemCode;
            goodReceipt.Lines.ItemDescription = doc.Lines.ItemDescription;
            goodReceipt.Lines.Quantity = qty;
            goodReceipt.Lines.BaseType = int.Parse(doc.DocObjectCodeEx);
            goodReceipt.Lines.BaseEntry = doc.DocEntry;
            goodReceipt.Lines.TransactionType = SAPbobsCOM.BoTransactionTypeEnum.botrntComplete;
            goodReceipt.Lines.BaseLine = doc.Lines.LineNum;

        }

        internal void AddQtyToAllDocGoodReceiptLine(Documents doc, Documents goodReceipt,List<DocumentLineModel> lines)
        {

            foreach (var line in lines)
            {
                doc.Lines.SetCurrentLine(line.VisOrder);
                AddQtyToDocGoodReceiptLine(doc, goodReceipt, line.Quantity);
            }
        }
        internal void AddLine(Documents doc, DocumentLineModel line)
        {
            doc.Lines.SetCurrentLine(0);
            if (!string.IsNullOrEmpty(doc.Lines.ItemCode))
            {
                doc.Lines.SetCurrentLine(doc.Lines.Count - 1);
                doc.Lines.Add();
            }
            doc.Lines.WarehouseCode = line.Warehouse;
            doc.Lines.Quantity = line.Quantity;
            doc.Lines.ItemCode = line.ItemCode;
            if(line.UomEntry!=null)
                doc.Lines.UoMEntry = Convert.ToInt32(line.UomEntry);
            if(line.LineVendor!=null)
                doc.Lines.LineVendor = line.LineVendor;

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
        }

        public void RemoveLinesOfDocument(Documents doc, List<DocumentLineModel> lines)
        {
            foreach (var line in lines)
            {

                RemoveLine(doc, line);
            }
        }

        private void RemoveLine(Documents doc, DocumentLineModel line)
        {
            doc.Lines.SetCurrentLine(line.VisOrder);
            doc.Lines.Delete();
        }

        public void AddQtyToExistingLine(Documents doc, DocumentLineModel docLine, double qty, int visOrder)
        {
           doc.Lines.SetCurrentLine(visOrder);
           docLine.Quantity += qty;
           UpdateLine(doc,docLine);
        }
        public void AddOrUpdateLinesForGoodReceiptType(DocumentModel doc,Documents originalDoc, Documents draftDoc, List<DocumentLineModel> existingLines)
        {
            for (int i = 0; i < doc.Lines.Count; i++)
            {
                if (existingLines.Any(x => x.BaseLine == doc.Lines[i].VisOrder))
                {
                    var visOrder = existingLines.First(x => x.BaseLine == doc.Lines[i].VisOrder).VisOrder;
                    Debug.WriteLine(draftDoc.DocEntry);
                    AddQtyToExistingLine(draftDoc, existingLines.First(x => x.BaseLine == doc.Lines[i].VisOrder),doc.Lines[i].Quantity, visOrder);
                    continue;
                }
                originalDoc.Lines.SetCurrentLine(doc.Lines[i].VisOrder);
                AddQtyToDocGoodReceiptLine(originalDoc, draftDoc, doc.Lines[i].Quantity);

            }

        }

    }
}
