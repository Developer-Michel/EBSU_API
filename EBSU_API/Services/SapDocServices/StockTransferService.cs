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
using EBSUStandardLibrary.Utilities.ExceptionError;

namespace EBSU_API.Services.SapDocServices
{
    public class StockTransferService:IStockTransferService
    {
        private readonly IStockTransferLineService _stockTransferLineService;
        public StockTransferService(IStockTransferLineService stockTransferLineService)
        {
            _stockTransferLineService = stockTransferLineService;
        }

 

        private StockTransfer GetDocTemplate(Company EBSU, BoObjectTypes docType)
        {
            return (StockTransfer)EBSU.GetBusinessObject(docType);
        }
        public StockTransfer GetDoc(Company EBSU, BoObjectTypes docType, int docEntry)
        {
            StockTransfer po = GetDocTemplate(EBSU,docType);
            po.GetByKey(docEntry);
            return po;
        }
        public int CreateDoc(Company EBSU, StockTransferModel docDto, BoObjectTypes boObjectType)//valeur par default equivalent a un null si boobject est laisser null lors de lappelle de la methode alors nous allons chercher le string objecttype dans lobject doc
        {
            StockTransfer doc = GetDocTemplate(EBSU,boObjectType);
            SetHeaderOfDoc(doc, docDto);
            _stockTransferLineService.AddLinesToDocument(doc, docDto.Lines);

            return Add(EBSU, doc);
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
        
        public void PendingApproval(Company EBSU,StockTransferModel docDto)
        {
            var doc = GetDoc(EBSU, SAPBoObjectConverter.ToBoObjectTypes(docDto.ObjectType), docDto.DocEntry);
            doc.UserFields.Fields.Item("U_status").Value = 5;
            Update(EBSU,doc);
        }
        public void ChangeDate(Documents doc, DateTime date)
        {
            doc.DocDate = date;
        }
        public void Update(Company EBSU, StockTransfer doc)
        {
            if (doc.Update() != 0) throw new FailedUpdateSapException("Failed while updating document to sap: " + EBSU.GetLastErrorDescription());

        }

        public int Add(Company EBSU, StockTransfer doc)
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

        public void ChangeDocStatus(Company EBSU,StockTransferModel docDto)
        {
            var doc = GetDoc(EBSU, SAPBoObjectConverter.ToBoObjectTypes(docDto.ObjectType), docDto.DocEntry);
            switch (docDto.Status)// O: open, C:close, L:canceled 
            {
                case 'L':
                    doc.Cancel();
                    doc.Close();
                    break;
            }
            Update(EBSU, doc);
        }

        public void UpdateLinesOfDoc(Company EBSU, StockTransferModel docDto)
        {
            var doc = GetDoc(EBSU, SAPBoObjectConverter.ToBoObjectTypes(docDto.ObjectType), docDto.DocEntry);
            _stockTransferLineService.UpdateLines(doc, docDto.Lines);


            Update(EBSU, doc);
        }

        public void RemoveLinesOfDoc(Company EBSU, StockTransferModel docDto)
        {
            StockTransfer doc = GetDoc(EBSU, SAPBoObjectConverter.ToBoObjectTypes(docDto.ObjectType), docDto.DocEntry);
            _stockTransferLineService.RemoveLinesOfDocument(doc, docDto.Lines);
            Update(EBSU, doc);
        }

        public void AddLinesToDoc(Company EBSU, StockTransferModel docDto)
        {
            var doc = GetDoc(EBSU, SAPBoObjectConverter.ToBoObjectTypes(docDto.ObjectType), docDto.DocEntry);
            _stockTransferLineService.AddLinesToDocument(doc, docDto.Lines);
            Update(EBSU, doc);
        }
    }
}
