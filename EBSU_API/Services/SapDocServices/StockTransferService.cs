using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using EBSU_API.Services.SapDocServices.Interface;
using EBSUStandardLibrary.MDL;
using EBSUStandardLibrary.MDL.Login;
using EBSUStandardLibrary.Utilities;
using EBSUStandardLibrary.Utilities.Converter;
using Microsoft.Extensions.Configuration;
using SAPbobsCOM;
using EBSUStandardLibrary.MDL.SapModel;
using EBSUStandardLibrary.MDL.SapModel.StockTransfers;
using EBSUStandardLibrary.MDL.StockTransferEntities;
using EBSUStandardLibrary.Models;
using EBSUStandardLibrary.Utilities.ExceptionError;

namespace EBSU_API.Services.SapDocServices
{
    public class StockTransferService:IStockTransferService
    {
        private readonly IStockTransferLineService _stockTransferLineService;
        private readonly Company EBSU;
        private readonly SapContext _context;
        public StockTransferService(Services.Interface.ICompanyService companyService, IStockTransferLineService stockTransferLineService, SapContext context)
        {
            _stockTransferLineService = stockTransferLineService;
            _context = context;
            EBSU = companyService.GetCompany();
        }

 

        private StockTransfer GetDocTemplate( BoObjectTypes docType)
        {
            return (StockTransfer)EBSU.GetBusinessObject(docType);
        }
        public StockTransfer GetDoc( BoObjectTypes docType, int docEntry)
        {
            StockTransfer po = GetDocTemplate(docType);
            po.GetByKey(docEntry);
            return po;
        }
        public int CreateDoc( StockTransferModel docDto, BoObjectTypes boObjectType)//valeur par default equivalent a un null si boobject est laisser null lors de lappelle de la methode alors nous allons chercher le string objecttype dans lobject doc
        {
            StockTransfer doc = GetDocTemplate(boObjectType);
            SetHeaderOfDoc(doc, docDto);
            _stockTransferLineService.AddLines(doc, docDto.Lines);

            return Add(doc);
        }

        private void SetHeaderOfDoc(StockTransfer doc, StockTransferModel docDto)
        {
            doc.Reference2 = DateTime.Now.ToString("HH:mm:ss.ff");
            doc.FromWarehouse = docDto.FromWhsCode;//////////////////////////////////// a tester si on retire le from et to dans le header
            doc.ToWarehouse = docDto.ToWhsCode;
            doc.Lines.Rate = 1;
            if (docDto.CardCode != null)
                doc.CardCode = docDto.CardCode;
            doc.Comments = docDto.Comments;
        }
        
        public void PendingApproval(StockTransferModel docDto)
        {
            var doc = GetDoc( SAPBoObjectConverter.ToBoObjectTypes(docDto.ObjectType), docDto.DocEntry);
            doc.UserFields.Fields.Item("U_status").Value = 5;
            Update(doc);
        }
        public void ChangeDate(Documents doc, DateTime date)
        {
            doc.DocDate = date;
        }
        public void Update( StockTransfer doc)
        {
            if (doc.Update() != 0) throw new FailedUpdateSapException("Failed while updating document to sap: " + EBSU.GetLastErrorDescription());

        }

        public int Add( StockTransfer doc)
        {
            if (doc.Add() == 0) return int.Parse(EBSU.GetNewObjectKey()); 
            throw new FailedUpdateSapException("Failed while adding document to sap: " + EBSU.GetLastErrorDescription());
        }



        public void SetLineToSpecificItemCode(StockTransfer doc, string itemCode)
        {
            for (int i = 0; i < doc.Lines.Count; i++)
            {
                doc.Lines.SetCurrentLine(i);
                if (doc.Lines.ItemCode == itemCode)
                {
                    return;

                }

            }

            throw new ApplicationException("Couldn't find the specified line at SetLineToSpecificItemCode()");
        }

        public void ChangeDocStatus(StockTransferModel docDto)
        {
            var doc = GetDoc( SAPBoObjectConverter.ToBoObjectTypes(docDto.ObjectType), docDto.DocEntry);
            switch (docDto.Status)// O: open, C:close, L:canceled 
            {
                case 'L':
                    doc.Cancel();
                    doc.Close();
                    break;
            }
            Update( doc);
        }

        public void UpdateLinesOfDoc( StockTransferModel docDto)
        {
            var doc = GetDoc(SAPBoObjectConverter.ToBoObjectTypes(docDto.ObjectType), docDto.DocEntry);
            _stockTransferLineService.UpdateLines(doc, docDto.Lines);


            Update( doc);
        }

        public void RemoveLinesOfDoc(StockTransferModel docDto)
        {
            StockTransfer doc = GetDoc(SAPBoObjectConverter.ToBoObjectTypes(docDto.ObjectType), docDto.DocEntry);
            _stockTransferLineService.RemoveLinesOfDocument(doc, docDto.Lines);
            Update(doc);
        }

        public void AddLinesToDoc( StockTransferModel docDto)
        {
            var doc = GetDoc(SAPBoObjectConverter.ToBoObjectTypes(docDto.ObjectType), docDto.DocEntry);
            _stockTransferLineService.AddLines(doc, docDto.Lines);
            Update(doc);
        }

        public int CreateStockTransferDraftDocForRequest(StockTransferModel docDto)
        {
            StockTransfer originalDoc = GetDoc(BoObjectTypes.oInventoryTransferRequest, docDto.DocEntry);
            StockTransfer draftDoc = GetDocTemplate(BoObjectTypes.oStockTransferDraft);
            draftDoc.DocObjectCode = BoObjectTypes.oStockTransfer;
            SetHeaderOfDoc(draftDoc, docDto);
            draftDoc.Lines.Delete();
            var newDocKey = Add(draftDoc);
            originalDoc.UserFields.Fields.Item("U_DelNoteDraft").Value = newDocKey;
            Update(originalDoc);
            return newDocKey;
        }
        public void AddQtyToStockTransferDraftDoc(StockTransferModel docDto)//va pousser des quantité dans un document draft
        {
            StockTransfer originalDoc = GetDoc(BoObjectTypes.oInventoryTransferRequest, docDto.DocEntry);
            var draftDocEntry = originalDoc.UserFields.Fields.Item("U_DelNoteDraft").Value;
            if (draftDocEntry == null)
            {
                var newDocKey = CreateStockTransferDraftDocForRequest(docDto);
                draftDocEntry = newDocKey;
            }
            StockTransfer draftDoc;

            draftDoc = GetDoc(BoObjectTypes.oStockTransferDraft, (int)draftDocEntry);
            //var existingLinesDto = existLines.Select(x => new DocumentLineModel() { DocEntry = x.DocEntry, UomEntry = Convert.ToInt32(x.UomEntry), Quantity = Convert.ToDouble(x.Quantity), BaseLine = Convert.ToInt32(x.BaseLine), VisOrder = Convert.ToInt32(x.VisOrder) }).ToList();
            //foreach (var line in existingLinesDto)
            //{
            //    draftDoc.Lines.SetCurrentLine(line.VisOrder);
            //    line.BinAllocations = new List<BinAllocation>();
            //    line.BinAllocations.Add(new BinAllocation { BinAbsEntry = draftDoc.Lines.BinAllocations.BinAbsEntry, Quantity = draftDoc.Lines.Quantity });
            //}
            _stockTransferLineService.AddOrUpdateLines(docDto, originalDoc, draftDoc);

            Update(draftDoc);
        }
    }
}
