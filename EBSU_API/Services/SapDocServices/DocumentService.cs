
using EBSU_API.Services.SapDocServices.Interface;
using EBSUStandardLibrary.MDL.Login;
using EBSUStandardLibrary.Models;
using EBSUStandardLibrary.Utilities.Converter;
using EBSUStandardLibrary.Utilities.ExceptionError;
using SAPbobsCOM;
using System.Diagnostics;
using EBSU_API.Services.SapDocServices.DocLinesServices.Interface;
using EBSUStandardLibrary.MDL.SapModel;
using EBSUStandardLibrary.MDL.SapModel.StockTransfers;
using EBSUStandardLibrary.Models.IdentityModels;
using EBSUStandardLibrary.Services.SapReadServices.FactoryStructure.Interface;

namespace EBSU_API.Services
{
    public class DocumentService : IDocumentService
    {
        private readonly IDocumentLineService _documentLineService;
        private readonly IPackageService _packageService;
        private readonly IOwhsService _owhsService;
        private readonly IObinService _obinService;
        private readonly Company EBSU;
        private readonly IStockTransferService _stockTransferService;
        private readonly SapContext _context;


        //private const string getReleasedProductionOrders = "select DocEntry, DocNum, U_WorkOrderRef, ItemCode, PlannedQty, CmpltQty, Warehouse, StartDate, StageNames = JSON_VALUE(REPLACE((SELECT _ = line.Name FROM WOR4 line WHERE line.DocEntry = wo.DocEntry FOR JSON PATH),'\"},{\"_\":\"',','),'$[0]._') from OWOR wo"; //+ " where Status = 'R'"; Use on the release
        //private const string getReleasedProductionOrdersWithWhsCode = "select DocEntry, DocNum, U_WorkOrderRef, ItemCode, PlannedQty, CmpltQty, Warehouse, StartDate, StageNames = JSON_VALUE(REPLACE((SELECT _ = line.Name FROM WOR4 line WHERE line.DocEntry = wo.DocEntry FOR JSON PATH),'\"},{\"_\":\"',','),'$[0]._') from OWOR wo where Warehouse = "; //+ " where Status = 'R'"; Use on the release
        public DocumentService(Interface.ICompanyService companyService, IDocumentLineService documentLineService, IStockTransferService stockTransferService, IPackageService packageService, IOwhsService owhsService, SapContext context, IObinService obinService)
        {
 
            _documentLineService = documentLineService;
            _stockTransferService = stockTransferService;
            _packageService = packageService;
            _owhsService = owhsService;
            _context = context;
            EBSU = companyService.GetCompany();
            _obinService = obinService;
        }


        private Documents GetDocTemplateByType( BoObjectTypes objectType)
        {
            return (Documents)EBSU.GetBusinessObject(objectType);
        }
        public Documents GetDoc(BoObjectTypes docType, int docEntry)
        {
            Documents doc = (Documents)EBSU.GetBusinessObject(docType);
            doc.GetByKey(docEntry);
            return doc;

        }

        public int CreateDoc(DocumentModel docDTO, BoObjectTypes boObjectType = BoObjectTypes.oSalesTaxAuthoritiesTypes)//valeur par default equivalent a un null si boobject est laisser null lors de lappelle de la methode alors nous allons chercher le string objecttype dans lobject doc
        {
            var objectType = boObjectType == BoObjectTypes.oSalesTaxAuthoritiesTypes ? SAPBoObjectConverter.ToBoObjectTypes(docDTO.ObjectType) : boObjectType;

            Documents doc = GetDocTemplateByType(objectType);
            SetUpDocumentsHeader(doc, docDTO);
            _documentLineService.AddLinesToDocument(doc, docDTO.Lines);
            return Add(doc);

        }
        /// <summary>
        /// seulement pour les sells order faire un CreateDraftDocForPurchaseDeliveryNote pour un opor
        /// </summary>
        /// <param name="doc"></param>
        /// <returns></returns>
        public int CreateDraftDocForDeliveryNote(DocumentModel doc) //Pas fini
        {
            Documents draftDoc; //odrf
            Documents originalDoc = GetDoc( SAPBoObjectConverter.ToBoObjectTypes("S"), doc.DocEntry); //ORDR
            draftDoc = GetDocTemplateByType( BoObjectTypes.oDrafts);
            SetUpDocumentsHeader(draftDoc,
                new DocumentModel()
                {
                    CardCode = originalDoc.CardCode,
                    NumAtCard = originalDoc.NumAtCard,
                    DocDueDate = originalDoc.DocDueDate,
                    DocDate = originalDoc.DocDate,
                    CardName = originalDoc.CardName,
                    RequireDate = originalDoc.RequriedDate
                });

            draftDoc.DocObjectCode = SAPBoObjectConverter.ToDeliveryNoteBoObjectTypes(originalDoc.DocObjectCode);
            _documentLineService.AddQtyToAllDocGoodReceiptLine(originalDoc,draftDoc,_context.Rdr1s.Where(x=>x.DocEntry==doc.DocEntry).Select(x=> new DocumentLineModel(){VisOrder = Convert.ToInt32(x.VisOrder),Quantity = 0}).ToList());
            var newDocKey = Add( draftDoc);
            originalDoc.UserFields.Fields.Item("U_DelNoteDraft").Value = newDocKey;
            Update( originalDoc);
            return newDocKey;




        }

        public int CreateDocForPurchaseDeliveryNote(DocumentModel doc)
        {
            Documents draftDoc; //odrf
            Documents originalDoc = GetDoc(SAPBoObjectConverter.ToBoObjectTypes("P"), doc.DocEntry); //ORDR
            draftDoc = GetDocTemplateByType(BoObjectTypes.oDrafts);
            SetUpDocumentsHeader(draftDoc,
                new DocumentModel()
                {
                    CardCode = originalDoc.CardCode,
                    NumAtCard = originalDoc.NumAtCard,
                    DocDueDate = originalDoc.DocDueDate,
                    DocDate = originalDoc.DocDate,
                    CardName = originalDoc.CardName,
                    RequireDate = originalDoc.RequriedDate
                });

            draftDoc.DocObjectCode = SAPBoObjectConverter.ToDeliveryNoteBoObjectTypes(originalDoc.DocObjectCode);
            var newDocKey = Add(draftDoc);
            originalDoc.UserFields.Fields.Item("U_DelNoteDraft").Value = newDocKey;
            Update(originalDoc);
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
            if (docDto.UNumAtCard != null)
                doc.UserFields.Fields.Item("U_userNumAtCard").Value = docDto.UNumAtCard;
            if (docDto.Reference2 != null)
                doc.Reference2 = docDto.Reference2;
            doc.Comments += docDto.Comments;
        }
        public void PendingApproval(DocumentModel docDto)
        {
            var doc = GetDoc(SAPBoObjectConverter.ToBoObjectTypes(docDto.ObjectType), docDto.DocEntry);
            doc.UserFields.Fields.Item("U_status").Value = 5;
            Update(doc);
        }

        //can add   reception line with the linenum known
        public void AddItemQtyOfDocInReceiptWithLine(Documents doc, Documents receiptNote, int lineNum, double quantity)
        {
            receiptNote.CardCode = doc.CardCode;
            receiptNote.CardName = doc.CardName;
            doc.Lines.SetCurrentLine(lineNum);
            _documentLineService.AddQtyToDocGoodReceiptLine(doc, receiptNote,new DocumentLineModel() { Quantity= quantity });
        }
        //can add  reception line without the linenum known (search by itemCode)
        public void AddItemQtyOfDocInReceipt(Documents doc, Documents receiptNote, string itemCode, double qty, int userId)
        {
            receiptNote.CardCode = doc.CardCode;
            receiptNote.CardName = doc.CardName;
            SetLineToSpecificItemCode(doc, itemCode);
            _documentLineService.AddQtyToDocGoodReceiptLine(doc, receiptNote, new DocumentLineModel() { Quantity = qty });
        }
        public void ChangeDate(Documents doc, DateTime date)
        {
            doc.DocDate = date;
        }
        public void Update(Documents doc)
        {

            if (doc.Update() != 0) throw new FailedUpdateSapException("Failed while updating document to sap: " + EBSU.GetLastErrorDescription());
        }

        public int Add(SAPbobsCOM.Documents doc)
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



        public void UpdateDocStatus(DocumentModel docDto)
        {
            var doc = GetDoc( SAPBoObjectConverter.ToBoObjectTypes(docDto.ObjectType), docDto.DocEntry);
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
            Update(doc);
        }

        public int SaveDraftToDocuments(int docEntry)//docentry of the draft
        {



            Documents doc = GetDoc(BoObjectTypes.oDrafts, docEntry);
            if (doc.SaveDraftToDocument() == 0)
            {
                doc.Remove();
                return int.Parse(EBSU.GetNewObjectKey());
            }

            throw new FailedUpdateSapException("Failed while saving draft to document with sap: " + EBSU.GetLastErrorDescription());


        }

        public int GoodReceiptPo(DocumentModel doc, AppUser user)
        {

            Documents receiptNote = (Documents)EBSU.GetBusinessObject(BoObjectTypes.oPurchaseDeliveryNotes);
            receiptNote.Comments += "USER: " + user.UserName + ":" + user.Id;
            var opor = GetDoc( BoObjectTypes.oPurchaseOrders, doc.DocEntry);
            receiptNote.Reference2 = opor.DocNum.ToString();
            if (doc.Lines.Count == 1)
            {
                int lineNum = doc.Lines[0].VisOrder + 1;
                receiptNote.Reference2 += "-" + lineNum;
                opor.Lines.SetCurrentLine(doc.Lines[0].VisOrder);
                receiptNote.UserFields.Fields.Item("U_userNumAtCard").Value = opor.Lines.ItemCode;
            }
            foreach (var line in doc.Lines)
            {
                AddItemQtyOfDocInReceiptWithLine(opor, receiptNote, line.VisOrder, line.Quantity);
            }

 

            var newDocKey = Add( receiptNote);

            return newDocKey;
        }
        public void AddLinesToDoc( DocumentModel docDto)
        {
            var doc = GetDoc( SAPBoObjectConverter.ToBoObjectTypes(docDto.ObjectType), docDto.DocEntry);
            _documentLineService.AddLinesToDocument(doc, docDto.Lines);
            Update( doc);
        }

        public void UpdateLinesOfDoc( DocumentModel docDto)
        {
            var doc = GetDoc( SAPBoObjectConverter.ToBoObjectTypes(docDto.ObjectType), docDto.DocEntry);
            
            _documentLineService.UpdateLines(doc, docDto.Lines);
            
            Update( doc);
        }
        public void RemoveLinesOfDoc( DocumentModel docDto)
        {
            var doc = GetDoc(SAPBoObjectConverter.ToBoObjectTypes(docDto.ObjectType), docDto.DocEntry);

            _documentLineService.RemoveLinesOfDocument(doc, docDto.Lines);

            Update(doc);
        }

        public void AddQtyToDeliveryDraftDoc( DocumentModel doc)//va pousser des quantité dans un document draft
        {
            Documents orignalDocuments = GetDoc(SAPBoObjectConverter.ToBoObjectTypes(doc.ObjectType), doc.DocEntry);
            var draftDocEntry = orignalDocuments.UserFields.Fields.Item("U_DelNoteDraft").Value;
            if (draftDocEntry == null)
            {
                var newDocKey = CreateDraftDocForDeliveryNote(doc);
                draftDocEntry = newDocKey;
            }
            Documents draftDoc;
            var type = SAPBoObjectConverter.ToIntValueFromBoObjectType(orignalDocuments.DocObjectCode);
            var existLines = _context.Drf1s.Where(x => x.DocEntry == (int)draftDocEntry).ToList();
           
            draftDoc = GetDoc(BoObjectTypes.oDrafts, (int)draftDocEntry);
            var existingLinesDto = existLines.Select(x => new DocumentLineModel() { DocEntry = x.DocEntry, UomEntry = Convert.ToInt32(x.UomEntry), Quantity = Convert.ToDouble(x.Quantity), BaseLine = Convert.ToInt32(x.BaseLine), VisOrder = Convert.ToInt32(x.VisOrder) }).ToList();
            foreach(var line in existingLinesDto)
            {
                draftDoc.Lines.SetCurrentLine(line.VisOrder);
                line.BinAllocations = new List<BinAllocation>();
                line.BinAllocations.Add(new BinAllocation { BinAbsEntry = draftDoc.Lines.BinAllocations.BinAbsEntry, Quantity=draftDoc.Lines.Quantity});
            }
            if(orignalDocuments.DocObjectCode == BoObjectTypes.oOrders)
            {
                foreach (var line in doc.Lines)
                {
                    line.BinAllocations = new List<BinAllocation>();
                    line.BinAllocations.Add(new BinAllocation { BinAbsEntry = _obinService.GetFinishGoodBinEntry(orignalDocuments.Lines.WarehouseCode), Quantity = line.Quantity });

                }
                _packageService.AddPackagesToDraft(orignalDocuments, draftDoc, doc);
            }
            _documentLineService.AddOrUpdateLinesForGoodReceiptType(doc, orignalDocuments, draftDoc, existingLinesDto);
           
            Update( draftDoc);
        }

        public void GenEntry( DocumentModel doc, UserDto user)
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
            Add(issue);
            int defBin = _owhsService.GetDefaultBin(doc.Lines[0].Warehouse);
            var whsCode = doc.Lines[0].Warehouse!.ToString();

            _stockTransferService.CreateDoc(
                new StockTransferModel()
                {
                    FromWhsCode = whsCode,
                    ToWhsCode = whsCode,
                    Comments = "User: "+ user.UserName,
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
                    }).ToList()});
        }

        public void GenExit(DocumentModel doc, UserDto user)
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
            Add(issue);
        }


    }
}
