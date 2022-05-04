
using EBSU_API.Services.SapDocServices.Interface;
using EBSUStandardLibrary.MDL.Login;
using EBSUStandardLibrary.MDL.SapModel;
using EBSUStandardLibrary.MDL.SapModel.StockTransfers;
using EBSUStandardLibrary.Models;
using EBSUStandardLibrary.Utilities.Converter;
using EBSUStandardLibrary.Utilities.ExceptionError;
using SAPbobsCOM;
using System.Diagnostics;
using System.Reflection.Metadata;
using EBSUStandardLibrary.Services.SapDocServices.Interface;


namespace EBSU_API.Services
{
    public class DocumentService : IDocumentService
    {
        private readonly SapContext _sapContext;
        private readonly IDocumentLineService _documentLineService;
        private readonly IPackageService _packageService;
        private readonly IObinService _obinService;
        private readonly IOwhsService _owhsService;
        private readonly IStockTransferService _stockTransferService;
        //private const string getReleasedProductionOrders = "select DocEntry, DocNum, U_WorkOrderRef, ItemCode, PlannedQty, CmpltQty, Warehouse, StartDate, StageNames = JSON_VALUE(REPLACE((SELECT _ = line.Name FROM WOR4 line WHERE line.DocEntry = wo.DocEntry FOR JSON PATH),'\"},{\"_\":\"',','),'$[0]._') from OWOR wo"; //+ " where Status = 'R'"; Use on the release
        //private const string getReleasedProductionOrdersWithWhsCode = "select DocEntry, DocNum, U_WorkOrderRef, ItemCode, PlannedQty, CmpltQty, Warehouse, StartDate, StageNames = JSON_VALUE(REPLACE((SELECT _ = line.Name FROM WOR4 line WHERE line.DocEntry = wo.DocEntry FOR JSON PATH),'\"},{\"_\":\"',','),'$[0]._') from OWOR wo where Warehouse = "; //+ " where Status = 'R'"; Use on the release
        private DocumentService(SapContext sapContext, IDocumentLineService documentLineService, IStockTransferService stockTransferService, IPackageService packageService, IObinService obinService, IOwhsService owhsService)
        {
            _sapContext = sapContext;
            _documentLineService = documentLineService;
            _stockTransferService = stockTransferService;
            _packageService = packageService;
            _obinService = obinService;
            _owhsService = owhsService;
        }


        private Documents GetDocTemplateByType(Company EBSU, BoObjectTypes objectType)
        {
            return (Documents)EBSU.GetBusinessObject(objectType);
        }
        public Documents GetDoc(Company EBSU, BoObjectTypes docType, int docEntry)
        {
            Documents doc = (Documents)EBSU.GetBusinessObject(docType);
            doc.GetByKey(docEntry);
            return doc;

        }

        public int CreateDoc(Company EBSU, DocumentModel docDTO, BoObjectTypes boObjectType = BoObjectTypes.oSalesTaxAuthoritiesTypes)//valeur par default equivalent a un null si boobject est laisser null lors de lappelle de la methode alors nous allons chercher le string objecttype dans lobject doc
        {
            var objectType = boObjectType == BoObjectTypes.oSalesTaxAuthoritiesTypes ? SAPBoObjectConverter.ToBoObjectTypes(docDTO.ObjectType) : boObjectType;

            Documents doc = GetDocTemplateByType(EBSU, objectType);
            SetUpDocumentsHeader(doc, docDTO);
            _documentLineService.AddLinesToDocument(doc, docDTO.Lines);
            return Add(EBSU, doc);

        }
        public int CreateDraftDocForDeliveryNote(Company EBSU, DocumentModel doc) //Pas fini
        {
            Documents draftDoc; //odrf
            Documents originalDoc = GetDoc(EBSU, SAPBoObjectConverter.ToBoObjectTypes("S"), doc.DocEntry); //ORDR
            draftDoc = GetDocTemplateByType(EBSU, BoObjectTypes.oDrafts);
            SetUpDocumentsHeader(draftDoc,
                new DocumentModel()
                {
                    CardCode = originalDoc.CardCode,
                    NumAtCard = originalDoc.NumAtCard,
                    DocDueDate = originalDoc.DocDueDate,
                    DocDate = originalDoc.DocDate,
                    CardName = originalDoc.CardName,
                    DocEntry = originalDoc.DocEntry,
                    RequireDate = originalDoc.RequriedDate
                });

            draftDoc.DocObjectCode = SAPBoObjectConverter.ToDeliveryNoteBoObjectTypes(originalDoc.DocObjectCode);
            //DocLineService.Instance.AddQtyToAllDocGoodReceiptLine(originalDoc,draftDoc,context.Rdr1.Where(x=>x.DocEntry==doc.DocEntry).Select(x=> new DocumentLineModel(){VisOrder = Convert.ToInt32(x.VisOrder),Quantity = Convert.ToDouble(x.Quantity)}).ToList());
            if (draftDoc.DocObjectCode == BoObjectTypes.oDeliveryNotes)
            {
                _packageService.AddPackagesToDocFromOriginDoc(draftDoc, originalDoc);
            }

            var newDocKey = Add(EBSU, draftDoc);

            originalDoc.UserFields.Fields.Item("U_DelNoteDraft").Value = newDocKey;
            Update(EBSU, originalDoc);
            return newDocKey;




        }

        private void SetUpDocumentsHeader(Documents doc, DocumentModel docDto)
        {
            if (docDto.Series != null)
                doc.Series = Convert.ToInt32(docDto.Series);
            if (docDto.NumAtCard != null)
                doc.NumAtCard = docDto.NumAtCard;
            if (docDto.DocDate != null)
                doc.DocDate = Convert.ToDateTime(docDto.DocDate);
            if (docDto.DocDueDate != null)
                doc.DocDueDate = Convert.ToDateTime(docDto.DocDueDate);
            if (docDto.CardCode != null)
                doc.CardCode = docDto.CardCode;
            if (docDto.RequireDate != null)
                doc.RequriedDate = Convert.ToDateTime(docDto.RequireDate);
            if (docDto.UNumAtCard != null)
                doc.UserFields.Fields.Item("U_userNumAtCard").Value = docDto.UNumAtCard;
        }
        public void PendingApproval(Company EBSU,DocumentModel docDto)
        {
            var doc = GetDoc(EBSU, SAPBoObjectConverter.ToBoObjectTypes(docDto.ObjectType), docDto.DocEntry);
            doc.UserFields.Fields.Item("U_status").Value = 5;
            Update(EBSU, doc);
        }

        //can add   reception line with the linenum known
        public void AddItemQtyOfDocInReceiptWithLine(Documents doc, Documents receiptNote, int lineNum, double quantity)
        {
            receiptNote.CardCode = doc.CardCode;
            receiptNote.CardName = doc.CardName;
            doc.Lines.SetCurrentLine(lineNum);
            _documentLineService.AddQtyToDocGoodReceiptLine(doc, receiptNote, quantity);
        }
        //can add  reception line without the linenum known (search by itemCode)
        public void AddItemQtyOfDocInReceipt(Documents doc, Documents receiptNote, string itemCode, double qty, int userId)
        {
            receiptNote.CardCode = doc.CardCode;
            receiptNote.CardName = doc.CardName;
            SetLineToSpecificItemCode(doc, itemCode);
            _documentLineService.AddQtyToDocGoodReceiptLine(doc, receiptNote, qty);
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
                Debug.WriteLine(i + " " + doc.Lines.ItemCode);
                if (doc.Lines.ItemCode == itemCode)
                {
                    return true;

                }

            }
            return false;
        }



        public void UpdateDocStatus(Company EBSU,DocumentModel docDto)
        {
            var doc = GetDoc(EBSU, SAPBoObjectConverter.ToBoObjectTypes(docDto.ObjectType), docDto.DocEntry);
            switch (docDto.Status)// O: open, C:close, L:canceled 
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
            Update(EBSU,doc);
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

        public int GoodReceiptPo(Company EBSU, DocumentModel doc, UserDto user)
        {
            using SapContext context = new SapContext();

            Documents receiptNote = (Documents)EBSU.GetBusinessObject(BoObjectTypes.oPurchaseDeliveryNotes);
            receiptNote.Comments += "USER: " + user.UserName + ":" + user.UserCode;
            //if (existingDoc != null)
            //    receiptProd.GetByKey(existingDoc.DocEntry);
            var opor = GetDoc(EBSU, BoObjectTypes.oPurchaseOrders, doc.DocEntry);
            foreach (var line in doc.Lines)
            {
                AddItemQtyOfDocInReceiptWithLine(opor, receiptNote, line.VisOrder, line.Quantity);
            }

            //if(existingDoc!=null)
            //    return Update(EBSU, receiptProd, userId);

            var newDocKey = Add(EBSU, receiptNote);

            return newDocKey;
        }
        public void AddLinesToDoc(Company EBSU, DocumentModel docDto)
        {
            var doc = GetDoc(EBSU, SAPBoObjectConverter.ToBoObjectTypes(docDto.ObjectType), docDto.DocEntry);
            _documentLineService.AddLinesToDocument(doc, docDto.Lines);
            Update(EBSU, doc);
        }

        public void UpdateLinesOfDoc(Company EBSU, DocumentModel docDto)
        {
            var doc = GetDoc(EBSU, SAPBoObjectConverter.ToBoObjectTypes(docDto.ObjectType), docDto.DocEntry);
            
            _documentLineService.UpdateLines(doc, docDto.Lines);
            
            Update(EBSU, doc);
        }
        public void RemoveLinesOfDoc(Company EBSU, DocumentModel docDto)
        {
            var doc = GetDoc(EBSU, SAPBoObjectConverter.ToBoObjectTypes(docDto.ObjectType), docDto.DocEntry);

            _documentLineService.RemoveLinesOfDocument(doc, docDto.Lines);

            Update(EBSU, doc);
        }

        public void AddQtyToDeliveryDraftDoc(Company EBSU, DocumentModel doc)//va pousser des quantité dans un document draft
        {
            Documents orignalDocuments = GetDoc(EBSU, SAPBoObjectConverter.ToBoObjectTypes(doc.ObjectType), doc.DocEntry);
            var draftDocEntry = orignalDocuments.UserFields.Fields.Item("U_DelNoteDraft").Value;
            if (draftDocEntry == null)
            {
                var newDocKey = CreateDraftDocForDeliveryNote(EBSU, doc);
                draftDocEntry = newDocKey;
            }
            Documents draftDoc;
            var type = SAPBoObjectConverter.ToIntValueFromBoObjectType(orignalDocuments.DocObjectCode);
            var existLines = _sapContext.Drf1s.Where(x => x.DocEntry == (int)draftDocEntry).ToList();
            var existingLinesDto = existLines.Select(x => new DocumentLineModel() { DocEntry = x.DocEntry, UomEntry = Convert.ToInt32(x.UomEntry), Quantity = Convert.ToDouble(x.Quantity), BaseLine = Convert.ToInt32(x.BaseLine), VisOrder = Convert.ToInt32(x.VisOrder) }).ToList();
            draftDoc = GetDoc(EBSU, BoObjectTypes.oDrafts, (int)draftDocEntry);
            _documentLineService.AddOrUpdateLinesForGoodReceiptType(doc, orignalDocuments, draftDoc, existingLinesDto);
            Update(EBSU, draftDoc);
        }

        public void GenEntry(Company EBSU, DocumentModel doc, UserDto user)
        {
            SAPbobsCOM.Documents issue = (Documents)EBSU.GetBusinessObject(BoObjectTypes.oInventoryGenEntry);


            foreach (var line in doc.Lines)
            {

                issue.Lines.ItemCode = line.ItemCode;
                issue.Lines.Quantity = line.Quantity;
                issue.Lines.WarehouseCode = line.Warehouse;
                issue.Lines.UoMEntry = line.UomEntry;
                issue.Lines.Rate = 1;
            }
            issue.Reference2 = DateTime.Now.ToString("HH:mm:ss.ff");

            issue.Comments = "User:" + user.UserName;
            Add(EBSU, issue);
            int defBin = _owhsService.GetDefaultBin(doc.Lines[0].Warehouse);
            var whsCode = doc.Lines[0].Warehouse!.ToString();

            _stockTransferService.InsertStockTransfer(EBSU,
                new StockTransferModel()
                {
                    FromWhsCode = whsCode,
                    ToWhsCode = whsCode,
                    Lines = doc.Lines.Select(x => new StockTransferLineModel()
                    {
                        FromWhsCode = whsCode,
                        WhsCode = whsCode,
                        FromBinAbsEntry = defBin,
                        ToBinAbsEntry = x.BinAllocations.First().BinAbsEntry,
                        ItemCode = x.ItemCode,
                        Quantity = x.Quantity,
                        UomEntry = x.UomEntry,
                        UReference = x.Reference
                    }).ToList()
                }, user);
        }

        public void GenExit(Company EBSU, DocumentModel doc, UserDto user)
        {
            SAPbobsCOM.Documents issue = (Documents)EBSU.GetBusinessObject(BoObjectTypes.oInventoryGenExit);

            foreach (var line in doc.Lines)
            {
                issue.Lines.ItemCode = line.ItemCode;
                issue.Lines.Quantity = line.Quantity;
                issue.Lines.WarehouseCode = line.Warehouse;
                issue.Lines.UoMEntry = line.UomEntry;
                // To bin management
                issue.Lines.BinAllocations.BinAbsEntry = line.BinAllocations[0].BinAbsEntry;
                issue.Lines.BinAllocations.Quantity = line.BinAllocations[0].Quantity;
            }

            issue.Reference2 = DateTime.Now.ToString("HH:mm:ss.ff");
            issue.Lines.Rate = 1;
            issue.Comments = doc.Comments + ", User:" + user.UserName;
            Add(EBSU, issue);
        }


    }
}
