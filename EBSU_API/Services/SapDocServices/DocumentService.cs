
using EBSUStandardLibrary.MDL.DocModel;
using EBSUStandardLibrary.MDL.ProductionOrderEntities;
using EBSUStandardLibrary.Utilities;
using EBSUStandardLibrary.Utilities.Converter;
using EBSUStandardLibrary.Utilities.ExceptionError;
using EBSUStandardLibrary.Utilities.Validator;
using Microsoft.Extensions.Configuration;

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EBSU_API.Models;
using EBSU_API.Services.SapDocServices;

using System.Diagnostics;
using System.Reflection;
using EBSU_API.Services.SapDocServices.SapDocLinesServices;
using EBSUStandardLibrary.MDL;
using EBSUStandardLibrary.MDL.FloorFeedBack;
using EBSUStandardLibrary.MDL.Login;
using EBSUStandardLibrary.Models;
using EBSUStandardLibrary.Utilities.Helper;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using SAPbobsCOM;
using ContextBoundObject = System.ContextBoundObject;


namespace EBSU_API.Services
{
    public class DocumentService
    {
        private readonly SapContext _sapContext;
        private readonly DocLineService _docLineService;
        private const string getReleasedProductionOrders = "select DocEntry, DocNum, U_WorkOrderRef, ItemCode, PlannedQty, CmpltQty, Warehouse, StartDate, StageNames = JSON_VALUE(REPLACE((SELECT _ = line.Name FROM WOR4 line WHERE line.DocEntry = wo.DocEntry FOR JSON PATH),'\"},{\"_\":\"',','),'$[0]._') from OWOR wo"; //+ " where Status = 'R'"; Use on the release
        private const string getReleasedProductionOrdersWithWhsCode = "select DocEntry, DocNum, U_WorkOrderRef, ItemCode, PlannedQty, CmpltQty, Warehouse, StartDate, StageNames = JSON_VALUE(REPLACE((SELECT _ = line.Name FROM WOR4 line WHERE line.DocEntry = wo.DocEntry FOR JSON PATH),'\"},{\"_\":\"',','),'$[0]._') from OWOR wo where Warehouse = "; //+ " where Status = 'R'"; Use on the release
        private DocumentService(SapContext sapContext)
        {
            _sapContext = sapContext;
            _docLineService = DocLineService.Instance;

        }



        public Documents GetDoc(Company EBSU, BoObjectTypes docType,int docEntry)
        {
            Documents doc = (Documents)EBSU.GetBusinessObject(docType);
            doc.GetByKey(docEntry);
            return doc;

        }
        public DocumentModel GetDocDto( int docEntry, string docType)
        {
            string tableName = SAPBoObjectConverter.ToTableName(docType);
           switch (tableName)
           {
                case "OPDN":
                    return OpdnService.Instance.GetDocDto(docEntry);
                default:
                    return new DocumentModel();
            }
           
            

           

        }

        public Documents CreateDoc(Company EBSU, DocumentModel docDTO,BoObjectTypes boObjectType=BoObjectTypes.oSalesTaxAuthoritiesTypes)//valeur par default equivalent a un null si boobject est laisser null lors de lappelle de la methode alors nous allons chercher le string objecttype dans lobject doc
        {
            var objectType = boObjectType == BoObjectTypes.oSalesTaxAuthoritiesTypes ? SAPBoObjectConverter.ToBoObjectTypes(docDTO.ObjectType) : boObjectType;
            
            Documents doc = (Documents)EBSU.GetBusinessObject(objectType);
            if(docDTO.Series!=null)
                doc.Series = Convert.ToInt32(docDTO.Series);
            if(docDTO.NumAtCard!=null)
                doc.NumAtCard = docDTO.NumAtCard;
            if(docDTO.DocDate!=null)
                doc.DocDate = Convert.ToDateTime(docDTO.DocDate);
            if (docDTO.DocDueDate != null)
                doc.DocDueDate = Convert.ToDateTime(docDTO.DocDueDate);
            if (docDTO.CardCode != null)
                doc.CardCode = docDTO.CardCode;
            if(docDTO.RequireDate!=null)
                doc.RequriedDate = Convert.ToDateTime(docDTO.RequireDate);
            if(docDTO.UNumAtCard!=null)
                doc.UserFields.Fields.Item("U_userNumAtCard").Value=docDTO.UNumAtCard;
            return doc;
        }
        public void PendingApproval(Documents doc)
        {
            doc.UserFields.Fields.Item("U_status").Value = 5;
        }

        //can add   reception line with the linenum known
        internal void AddItemQtyOfDocInReceiptWithLine(Documents doc, Documents receiptNote,int lineNum,double quantity)
        {
            receiptNote.CardCode = doc.CardCode;
            receiptNote.CardName = doc.CardName;
            doc.Lines.SetCurrentLine(lineNum);
            _docLineService.AddQtyToDocGoodReceiptLine(doc, receiptNote, quantity);
        }
        //can add  reception line without the linenum known (search by itemCode)
        internal void AddItemQtyOfDocInReceipt(Documents doc, Documents receiptNote, string itemCode, double qty, int userId)
        {
            receiptNote.CardCode = doc.CardCode;
            receiptNote.CardName = doc.CardName;
            SetLineToSpecificItemCode(doc, itemCode);
            _docLineService.AddQtyToDocGoodReceiptLine(doc, receiptNote, qty);
        }
        public void ChangeDate(Documents doc, DateTime date)
        {
            doc.DocDate = date;
        }
        public void Update(Company EBSU, Documents doc)
        {

                if (doc.Update() != 0) throw new FailedUpdateSapException("Failed while updating document to sap: " + EBSU.GetLastErrorDescription());
        }

        public int Add(Company EBSU, SAPbobsCOM.Documents doc)
        {
            if (doc.Add() != 0) throw new FailedUpdateSapException("Failed while adding document to sap: " + EBSU.GetLastErrorDescription());
            return int.Parse(EBSU.GetNewObjectKey());
        }




        public bool SetLineToSpecificItemCode(Documents doc, string itemCode)
        {
            for (int i = 0; i < doc.Lines.Count; i++)
            {
                doc.Lines.SetCurrentLine(i);
                Debug.WriteLine(i+" "+doc.Lines.ItemCode);
                if (doc.Lines.ItemCode == itemCode)
                {
                    return true;
                    
                }

            }
            return false;
        }



        public void UpdateDocStatus(Documents doc, char docStatus)
        {
            switch (docStatus)// O: open, C:close, L:canceled 
            {
                case 'O':
                    doc.Reopen();
                    break;
                case 'C':
                    doc.Close();
                    break;
                case 'L':
                    doc.Close();

                    for (int i = 0; i < doc.Lines.Count; i++)
                    {
                        doc.Lines.SetCurrentLine(i);
                        doc.Lines.LineStatus = BoStatus.bost_Close;
                    }
                    doc.Cancel();
                    break;
            }
        }






        // Cédryk side for now

        public ProductionOrder GetProductionOrder(Company EBSU, int docEntry)
        {
            SAPbobsCOM.ProductionOrders productionOrder = (ProductionOrders)EBSU.GetBusinessObject(BoObjectTypes.oProductionOrders);
            productionOrder.GetByKey(docEntry);
            return new ProductionOrder(productionOrder);
        }

        public List<ProductionOrder> GetReleasedProductionOrders(Company EBSU, string whsCode = "")
        {
            List<ProductionOrder> result = new List<ProductionOrder>();
            Recordset Rset = (Recordset)EBSU.GetBusinessObject(BoObjectTypes.BoRecordset);
            if (whsCode.Equals(""))
                Rset.DoQuery(getReleasedProductionOrders);
            else
                Rset.DoQuery(getReleasedProductionOrdersWithWhsCode + "'" + whsCode + "'");

            for (int i = 0; i < Rset.RecordCount; i++)
            {
                result.Add(new ProductionOrder(
                    docEntry: int.Parse(Rset.Fields.Item(0).Value.ToString()),
                    docNum: int.Parse(Rset.Fields.Item(1).Value.ToString()),
                    workOrderRef: Rset.Fields.Item(2).Value.ToString(),
                    itemCode: Rset.Fields.Item(3).Value.ToString(),
                    plannedQty: double.Parse(Rset.Fields.Item(4).Value.ToString()),
                    completedQty: double.Parse(Rset.Fields.Item(5).Value.ToString()),
                    whsCode: Rset.Fields.Item(6).Value.ToString(),
                    startDate: DateTime.Parse(Rset.Fields.Item(7).Value.ToString()),
                    stageNamesWithComma: Rset.Fields.Item(8).Value.ToString()
                    ));
                Rset.MoveNext();
            }
            result.Sort();
            return result;
        }
        /*
        public bool AddProductionOrderCompletedQuantity(int docEntry, double addedCompletedQuantity)
        {
            SAPbobsCOM.ProductionOrders productionOrder = (ProductionOrders)ConnectionFactory.Instance.GetSapCompany().GetBusinessObject(BoObjectTypes.oProductionOrders);
            productionOrder.GetByKey(docEntry);

            if (productionOrder.CompletedQuantity + addedCompletedQuantity > productionOrder.PlannedQuantity)
                return false;

            // change completed quantity

            return true;
        }*/

        //must be seperated from opor because it have to be updated

        public void AddQtyToDeliveryDraftDoc(Company EBSU, DocumentModel doc)//doc is the baseDocument
        {

           OdrfService.Instance.AddQtyWithUpdateOptionForDeliveryNote(EBSU, doc);

        }

        public int SaveDraftToDocuments(Company EBSU, int docEntry)//docentry of the draft
        {
          
           

                Documents doc = GetDoc(EBSU, BoObjectTypes.oDrafts, docEntry);
                if (doc.SaveDraftToDocument() == 0)
                {
                    doc.Remove();
                    return int.Parse(EBSU.GetNewObjectKey());
                }

                throw new FailedUpdateSapException("Failed while saving draft to document with sap: " + EBSU.GetLastErrorDescription());
            

        }

        public int AddQtyToOpor(Company EBSU,DocumentModel doc,UserDto user)
        {
            using SapContext context = new SapContext();
            
            Documents receiptNote = (Documents)EBSU.GetBusinessObject(BoObjectTypes.oPurchaseDeliveryNotes);
            receiptNote.Comments += "USER: " + user.UserName+":"+user.UserCode;
            //if (existingDoc != null)
            //    receiptProd.GetByKey(existingDoc.DocEntry);
            var opor = GetDoc(EBSU, BoObjectTypes.oPurchaseOrders, doc.DocEntry);
            foreach (var line in doc.Lines)
            {
                AddItemQtyOfDocInReceiptWithLine(opor, receiptNote,line.VisOrder,line.Quantity);
            }
            
            //if(existingDoc!=null)
            //    return Update(EBSU, receiptProd, userId);
            
            var newDocKey =    Add(EBSU, receiptNote);

            return newDocKey;
        }

        public int CreateDraftDocForDeliveryNote(Company EBSU, DocumentModel doc) //Pas fini
        {
            Documents draftDoc; //odrf
            Documents originalDoc = documentService.GetDoc(EBSU, SAPBoObjectConverter.ToBoObjectTypes("S"), doc.DocEntry); //ORDR

            draftDoc = documentService.CreateDoc(EBSU,
                new DocumentModel()
                {
                    CardCode = originalDoc.CardCode,
                    NumAtCard = originalDoc.NumAtCard,
                    DocDueDate = originalDoc.DocDueDate,
                    DocDate = originalDoc.DocDate,
                    CardName = originalDoc.CardName,
                    DocEntry = originalDoc.DocEntry,
                    RequireDate = originalDoc.RequriedDate,
                }, BoObjectTypes.oDrafts);

            draftDoc.DocObjectCode = SAPBoObjectConverter.ToDeliveryNoteBoObjectTypes(originalDoc.DocObjectCode);
            //DocLineService.Instance.AddQtyToAllDocGoodReceiptLine(originalDoc,draftDoc,context.Rdr1.Where(x=>x.DocEntry==doc.DocEntry).Select(x=> new DocumentLineModel(){VisOrder = Convert.ToInt32(x.VisOrder),Quantity = Convert.ToDouble(x.Quantity)}).ToList());
            if (draftDoc.DocObjectCode == BoObjectTypes.oDeliveryNotes)
            {
                PackageService.Instance.AddPackagesToDocFromOriginDoc(draftDoc, originalDoc);
            }

            var newDocKey = documentService.Add(EBSU, draftDoc);

            originalDoc.UserFields.Fields.Item("U_DelNoteDraft").Value = newDocKey;
            documentService.Update(EBSU, originalDoc);
            return newDocKey;




        }
        public void AddQtyWithUpdateOptionForDeliveryNote(Company EBSU, DocumentModel doc)//va pousser des quantité dans un document draft
        {
            Documents orignalDocuments = documentService.GetDoc(EBSU, SAPBoObjectConverter.ToBoObjectTypes(doc.ObjectType), doc.DocEntry);
            var draftDocEntry = orignalDocuments.UserFields.Fields.Item("U_DelNoteDraft").Value;
            if (draftDocEntry == null)
            {
                var newDocKey = CreateDraftDocForDeliveryNote(EBSU, doc);
                draftDocEntry = newDocKey;
            }
            Documents draftDoc;
            var type = SAPBoObjectConverter.ToIntValueFromBoObjectType(orignalDocuments.DocObjectCode);
            var existLines = context.Drf1.Where(x => x.DocEntry == (int)draftDocEntry).ToList();
            var existingLinesDto = existLines.Select(x => new DocumentLineModel() { DocEntry = x.DocEntry, UomEntry = x.UomEntry, Quantity = Convert.ToDouble(x.Quantity), BaseLine = Convert.ToInt32(x.BaseLine), VisOrder = Convert.ToInt32(x.VisOrder) }).ToList();
            draftDoc = GetDoc(EBSU, BoObjectTypes.oDrafts, (int)draftDocEntry);
            _docLineService.AddOrUpdateLinesForGoodReceiptType(doc, orignalDocuments, draftDoc, existingLinesDto);
            Update(EBSU, draftDoc);
        }

    }
}
