using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using EBSUStandardLibrary.MDL;
using EBSUStandardLibrary.Utilities;
using EBSUStandardLibrary.Utilities.Converter;
using Microsoft.Extensions.Configuration;
using SAPbobsCOM;
using EBSUStandardLibrary.MDL.DocModel;
using EBSUStandardLibrary.Utilities.ExceptionError;

namespace EBSU_API.Services.SapDocServices
{
    public class StockTransferService
    {
        private IConfigurationRoot appSettings { get; set; }

        private StockTransferService()
        {
            var configurationBuilder = new ConfigurationBuilder();
            var path = Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json");
            configurationBuilder.AddJsonFile(path, false);
            appSettings = configurationBuilder.Build();

        }

        public static StockTransferService Instance { get; } = new StockTransferService();
        public StockTransfer GetDoc(Company EBSU, BoObjectTypes docType, int docEntry)
        {
            StockTransfer po = (StockTransfer)EBSU.GetBusinessObject(docType);
            po.GetByKey(docEntry);
            return po;
        }
        public StockTransfer CreateDoc(Company EBSU, DocumentModel docDTO)
        {
            StockTransfer doc = (StockTransfer)EBSU.GetBusinessObject(SAPBoObjectConverter.ToBoObjectTypes(docDTO.ObjectType));
            if (docDTO.DocDate != null)
                doc.DocDate = Convert.ToDateTime(docDTO.DocDate);
            if (docDTO.DocDueDate != null)
                doc.DueDate = Convert.ToDateTime(docDTO.DocDueDate);
            if (docDTO.CardCode != null)
                doc.CardCode = docDTO.CardCode;
            if (docDTO.UNumAtCard != null)
                doc.UserFields.Fields.Item("U_userNumAtCard").Value = docDTO.UNumAtCard;
            if (docDTO.FromWarehouse != null)
                doc.FromWarehouse = docDTO.FromWarehouse;
            if (docDTO.ToWarehouse != null)
                doc.ToWarehouse = docDTO.ToWarehouse;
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
        public MethodResponse<string> UpdateDoc(Company EBSU, StockTransfer doc, int userId)
        {
            try
            {
                if (doc.Update() == 0)
                {
                    return new MethodResponse<string>(true, "succes");
                }

                throw new FailedUpdateSapException("Failed while updating document to sap: " + EBSU.GetLastErrorDescription() + " userId: " + userId);
            }
            catch (FailedUpdateSapException ex)
            {
                Logger.Log(ex.Message);
                return new MethodResponse<string>(false, ex.Message);
            }
        }

        public MethodResponse<string> AddDoc(Company EBSU, StockTransfer doc, int userId)
        {
            try
            {
                if (doc.Add() == 0)
                {
                    return new MethodResponse<string>(true, EBSU.GetNewObjectKey());
                }

                throw new FailedUpdateSapException("Failed while adding document to sap: " + EBSU.GetLastErrorDescription() + " userId: " + userId);
            }
            catch (FailedUpdateSapException ex)
            {
                Logger.Log(ex.Message);
                return new MethodResponse<string>(false, ex.Message);
            }
        }



        public bool SetLineToSpecificItemCode(StockTransfer doc, string itemCode)
        {
            for (int i = 0; i < doc.Lines.Count; i++)
            {
                doc.Lines.SetCurrentLine(i);
                Debug.WriteLine(i + " " + doc.Lines.ItemCode);
                if (doc.Lines.ItemCode == itemCode)
                {
                    return true;

                }

            }
            return false;
        }

        public void UpdateDocStatus(StockTransfer doc, char docStatus)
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
