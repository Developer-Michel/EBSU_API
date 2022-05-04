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
        private StockTransferService(IStockTransferLineService stockTransferLineService)
        {
            _stockTransferLineService = stockTransferLineService;
        }

        public void InsertStockTransfer(Company EBSU, StockTransferModel docDto,UserDto user)
        {
            var doc = CreateDoc(EBSU, docDto, BoObjectTypes.oStockTransfer);
            doc.Comments = "User:" + user.UserName;
            _stockTransferLineService.AddLinesToDocument(doc,docDto.Lines);
            Add(EBSU, doc);

        }
        public StockTransfer GetDoc(Company EBSU, BoObjectTypes docType, int docEntry)
        {
            StockTransfer po = (StockTransfer)EBSU.GetBusinessObject(docType);
            po.GetByKey(docEntry);
            return po;
        }
        public StockTransfer CreateDoc(Company EBSU, StockTransferModel docDto, BoObjectTypes boObjectType = BoObjectTypes.oSalesTaxAuthoritiesTypes)//valeur par default equivalent a un null si boobject est laisser null lors de lappelle de la methode alors nous allons chercher le string objecttype dans lobject doc
        {
            var objectType = boObjectType == BoObjectTypes.oSalesTaxAuthoritiesTypes ? SAPBoObjectConverter.ToBoObjectTypes(docDto.ObjectType) : boObjectType;
            StockTransfer doc = (StockTransfer)EBSU.GetBusinessObject(boObjectType);
            doc.Reference2 = DateTime.Now.ToString("HH:mm:ss.ff");
            doc.FromWarehouse = docDto.FromWhsCode;//////////////////////////////////// a tester si on retire le from et to dans le header
            doc.ToWarehouse = docDto.ToWhsCode;
            doc.Lines.Rate = 1;
            if (docDto.CardCode != null)
                doc.CardCode  = docDto.CardCode;
            return doc;
        }
        public void PendingApproval(StockTransfer doc)
        {
            doc.UserFields.Fields.Item("U_status").Value = 5;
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

        public void ChangeDocStatus(StockTransfer doc, char docStatus)
        {
            switch (docStatus)// O: open, C:close, L:canceled 
            {
                case 'L':
                    doc.Cancel();
                    doc.Close();
                    break;
            }
        }
    }
}
