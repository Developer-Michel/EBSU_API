//using System.Runtime.InteropServices.WindowsRuntime;
using EBSU_API.Services;
using EBSU_API.Services.SapDocServices;
using EBSU_API.Services.SapDocServices.SapDocLinesServices;
using EBSUStandardLibrary.MDL;
using EBSUStandardLibrary.MDL.DataStructure;
using EBSUStandardLibrary.MDL.FloorFeedBack;
using EBSUStandardLibrary.MDL.SapModel;
using SAPbobsCOM;
using System.Diagnostics;
using EBSU_API.Models;
using EBSU_API.Services.Interface;
using EBSU_API.Services.SapDocServices.Interface;
using EBSUStandardLibrary.MDL.SapModel.DocLineModel;
using EBSUStandardLibrary.MDL.SapModel.ResourceHierarchy;
using EBSUStandardLibrary.Models;
using EBSUStandardLibrary.Models.SapModelsStruct;
using ICompanyService = EBSU_API.Services.Interface.ICompanyService;

namespace EBSU_API.Services
{
    public class NestingService:INestingService
    {
        private readonly SapContext _context;
        private readonly IProductionOrdersService _productionOrdersService;
        private readonly IDocumentService _documentService;
        private readonly Company EBSU; 
        public NestingService(IDocumentService documentService, IProductionOrdersService productionOrdersService, SapContext context, ICompanyService companyService)
        {
            _documentService = documentService;
            _productionOrdersService = productionOrdersService;
            _context = context;
            EBSU = companyService.GetCompany();
        }


        public void AddOporReleaseQtyForSaw(AddProductionQtyDto doc)
        {
            Documents receiptProd = (Documents)EBSU.GetBusinessObject(BoObjectTypes.oPurchaseDeliveryNotes);

            var owor = _context.Owors.First(x => x.DocEntry == doc.DocEntry); 
            if (!_context.Opors.Any(x => x.DocNum == Convert.ToInt32(owor.UWorkOrderRef))) throw new Exception("no opor exist with this doc num");
         
            var opor = _context.Opors.First(x => x.DocNum == Convert.ToInt32(owor.UWorkOrderRef));

            double totalQty = Convert.ToInt32(_context.Por1s.Where(x => x.DocEntry == opor.DocEntry).Sum(x => x.Quantity));
            double melamineQty = Math.Round((doc.Quantity / totalQty * 100), 3);
            Debug.WriteLine(melamineQty);
            _productionOrdersService.AddReleaseQty( doc);
            _documentService.AddItemQtyOfDocInReceiptWithLine(_documentService.GetDoc( BoObjectTypes.oPurchaseOrders, opor.DocEntry), receiptProd, doc.LineNumOpor,doc.Quantity);
        }

        public int CreateWorkOrderAfterNestingCreation(GenerateProductionOrdersDto generateDto)
        {
            var docEntry =
                _productionOrdersService.GenerateWorkOrdersFromNothing(new ProductionOrdersModel(){ItemCode = generateDto.ItemCode,
                    StartDate = generateDto.Date,
                    EndDate = generateDto.Date,
                    PlannedQty = generateDto.Quantity,
                    ReceiptBin = generateDto.ReceiptBin, WorkOrderRef = generateDto.WorkOrderRef,Father = generateDto.Father});


            _productionOrdersService.ChangeRoutingDocument(new UpdateOworDto(){DocEntry = docEntry, WhsCode = generateDto.WhsCode });
            var wor4s = _context.Wor4s.Where(x => x.DocEntry == docEntry).ToList();
            foreach (var wor4 in wor4s)
            {
                wor4.UDfltFromBinCode = generateDto.FromBinCode;
                _context.Update(wor4);
            }
            var i = _context.SaveChanges();
            return docEntry;
        }
        public void CreateNesting(GenerateNestingDTO dto)
        {
            ProductionOrders po = (ProductionOrders)EBSU.GetBusinessObject(BoObjectTypes.oProductionOrders);
            int docEntry = _productionOrdersService.GenerateWorkOrdersFromNothing(new ProductionOrdersModel(){ItemCode="SCIE",StartDate = dto.Date, EndDate = dto.Date, PlannedQty = dto.QuantityOfMelamine,  ReceiptBin = dto.ReceiptBin });
            var resourceTimeConverter = dto.TimeOfResource / dto.QuantityOfMelamine;
            _productionOrdersService.ChangeRoutingDocument(new UpdateOworDto(){DocEntry = docEntry,WhsCode = dto.WhsCode}, resourceTimeConverter);
            po.GetByKey(docEntry);
            //nesting is a po
            var newOporDocEntry = _documentService.CreateDoc(
                new DocumentModel
                {
                    CardCode = "F0000041",
                    NumAtCard = dto.NumAtCard,
                    DocDate = po.StartDate,
                    DocDueDate = po.DueDate,
                    Lines = dto.Items,
                    Series = 62,
                    ObjectType = "P"
                });

            //set melamine item to create the parts
            po.Lines.SetCurrentLine(po.Lines.Count - 1);
            po.Lines.ItemNo = dto.MelamineCode;
            //reference for the nesting 
            po.UserFields.Fields.Item("U_WorkOrderRef").Value =
                $"{_context.Opors.First(x => x.DocEntry == newOporDocEntry).DocNum}";
            _productionOrdersService.Update( po);
            //update the default bin with sql no other way
            var wor4 = _context.Wor4s.First(x => x.DocEntry == docEntry);
            wor4.UDfltFromBinCode = dto.FromBinCode;
            _context.Update(wor4);
            //afect the changes made
            po = _productionOrdersService.GetDoc(docEntry);
            _productionOrdersService.Update(po);
        }

        public void ReleaseNesting( int docEntry)
        {
            List<int> allSubWorkOrdersDocEntry = _context.Owors.Where(x => x.UFatherWodocEntry == docEntry)
                .Select(x => x.DocEntry).ToList();
            ProductionOrders po = (ProductionOrders)EBSU.GetBusinessObject(BoObjectTypes.oProductionOrders);
            po.GetByKey(docEntry);
            _productionOrdersService.UpdateStatusOwor(po, "R");
            _productionOrdersService.Update(po);
            for (int i = 0; i < allSubWorkOrdersDocEntry.Count; i++)
            {
                po.GetByKey(allSubWorkOrdersDocEntry[i]);
                _productionOrdersService.UpdateStatusOwor(po, "R");
                _productionOrdersService.Update( po);
            }
        }
        public void CompleteNesting(int docEntry)
        {
            var po = _productionOrdersService.GetDoc(docEntry);
            _productionOrdersService.UpdateStatusOwor(po, "C");
            _productionOrdersService.Update(po);
        }


    }
}
