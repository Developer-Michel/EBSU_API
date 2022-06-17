//using EBSU_API.Helpers;
//using EBSU_API.Services.Interface;
//using EBSU_API.Services.SapDocServices.Interface;
//using EBSUStandardLibrary.MDL.DataStructure;
//using EBSUStandardLibrary.MDL.PurchaseOrderEntities;
//using EBSUStandardLibrary.MDL.StockTransferEntities;
//using EBSUStandardLibrary.Models;
//using EBSUStandardLibrary.Utilities;
//using SAPbobsCOM;

//namespace EBSU_API.Services
//{
//    public class TransferAndroidService:ITransferAndroidService
//    {
//        private readonly IDocumentService _documentService;
//        private readonly IAchatAutomatiseService _achatAutomatiseService;
//        public TransferAndroidService(IDocumentService documentService, IAchatAutomatiseService achatAutomatiseService)
//        {
//            _documentService = documentService;
//            _achatAutomatiseService = achatAutomatiseService;
//        }

//        //   ****   All Posts : StockTransferDTO, InventoryGenEntry/Exit   ****


//        //Concerne l'application android pour transferer le stock de bin en bin
//        public bool InsertStockTranfer(Company company, StockTransferDTO transfer)
//        {
//            SAPbobsCOM.StockTransfer stockTransfer = (SAPbobsCOM.StockTransfer)company.GetBusinessObject(BoObjectTypes.oStockTransfer);
//            try
//            {
//                int docNum = stockTransfer.DocEntry;

//                stockTransfer.Reference2 = DateTime.Now.ToString("HH:mm:ss.ff");
//                stockTransfer.FromWarehouse = transfer.FromWhsCode;
//                stockTransfer.ToWarehouse = transfer.ToWhsCode;
//                stockTransfer.Lines.Rate = 1;
//                stockTransfer.Lines.Quantity = transfer.Quantity;
//                stockTransfer.Lines.ItemCode = transfer.ItemCode;
//                stockTransfer.Lines.WarehouseCode = transfer.ToWhsCode;
//                stockTransfer.Lines.FromWarehouseCode = transfer.FromWhsCode;
//                stockTransfer.Lines.UoMEntry = transfer.UomAbsEntry;
//                stockTransfer.Comments = "User:" + transfer.Username;
//                //From Which bin?
//                if (transfer.FromBinAbsEntry > 0)
//                {
//                    stockTransfer.Lines.BinAllocations.BinActionType = SAPbobsCOM.BinActionTypeEnum.batFromWarehouse;
//                    stockTransfer.Lines.BinAllocations.BinAbsEntry = transfer.FromBinAbsEntry;
//                    stockTransfer.Lines.BinAllocations.Quantity = transfer.Quantity;
//                    stockTransfer.Lines.BinAllocations.AllowNegativeQuantity = SAPbobsCOM.BoYesNoEnum.tNO;
//                    stockTransfer.Lines.BinAllocations.Add();
//                }
//                //To which bin?
//                if (transfer.ToBinAbsEntry > 0)
//                {
//                    stockTransfer.Lines.BinAllocations.BinActionType = SAPbobsCOM.BinActionTypeEnum.batToWarehouse;
//                    stockTransfer.Lines.BinAllocations.BinAbsEntry = transfer.ToBinAbsEntry;
//                    stockTransfer.Lines.BinAllocations.Quantity = transfer.Quantity;
//                    string uRef = "UserRef:" + transfer.UserRef;
//                    stockTransfer.Lines.UserFields.Fields.Item("U_Reference").Value = uRef.Substring(0, uRef.Length > 75 ? 75 : uRef.Length ); 
//                }

//                if (stockTransfer.Add() == 0)
//                {
//                    Console.WriteLine(docNum);
//                    return true;
//                }
//                else
//                {
//                    Logger.Log(docNum.ToString() + company.GetLastErrorDescription());
//                }
//                Console.WriteLine(docNum);
//                return false;

//            }
//            catch (Exception ex)
//            {
//                Logger.Log(ex.Message);
//                return false;
//            }
//        }

//        public bool IsBinEmpty(Company EBSU, string binCode)
//        {
//            try
//            {
//                SAPbobsCOM.Recordset Rset = (Recordset)EBSU.GetBusinessObject(BoObjectTypes.BoRecordset);

//                Rset.DoQuery(string.Format(SqlQueriesHelper.Instance.GetSqlQuery(ServiceChoice.TransferAndroidService, "getAllItemsInBin"), binCode));
//                Rset.MoveFirst();
//                if (Rset.Fields.Item(0).IsNull() == SAPbobsCOM.BoYesNoEnum.tYES) return true;


//            }
//            catch (Exception ex)
//            {
//                Logger.Log(ex.Message);
//            }
//            return false;
//        }
//        public List<ItemDTO> GetAllItems(Company EBSU)
//        {
//            SAPbobsCOM.Recordset Rset = (Recordset)EBSU.GetBusinessObject(BoObjectTypes.BoRecordset);
//            List<ItemDTO> items = new List<ItemDTO>();
//            Rset.DoQuery(SqlQueriesHelper.Instance.GetSqlQuery(ServiceChoice.TransferAndroidService, "getAllItems"));
//            for (int i = 0; i < Rset.RecordCount; i++)
//            {
//                string barCodes = Rset.Fields.Item("BarCode").Value.ToString();
//                string bpCatalogNumbers = Rset.Fields.Item("BpCatalogNumbers").Value.ToString();
//                ItemDTO item = new ItemDTO(Rset.Fields.Item(0).Value.ToString(), Rset.Fields.Item(1).Value.ToString(), bpCatalogNumbers);

//                item.BarCodes = barCodes.Length > 0 ? new List<string>(barCodes.Split(";")) : new List<string>();

//                items.Add(item);
//                Rset.MoveNext();
//            }
//            return items;
//        }
//        public bool InventoryGenEntry(Company EBSU, InventoryEntryExitDTO inputDTO)
//        {
//            SAPbobsCOM.Documents issue = (Documents)EBSU.GetBusinessObject(BoObjectTypes.oInventoryGenEntry);
//            try
//            {
//                int issueDocNum = issue.DocNum;

//                int defBin = GetDefaultBinOfWhs(EBSU, inputDTO.FromWhsCode);

//                // Add paramaters to issue
//                issue.Lines.ItemCode = inputDTO.ItemCode;
//                issue.Lines.Quantity = inputDTO.Quantity;
//                issue.Lines.WarehouseCode = inputDTO.FromWhsCode;
//                issue.Lines.UoMEntry = inputDTO.UoMEntry;
//                // To bin management
//                //issue.Lines.BinAllocations.BinAbsEntry = defBin;
//                //issue.Lines.BinAllocations.Quantity = inputDTO.Quantity;
//                // Other settings
//                issue.Reference2 = DateTime.Now.ToString("HH:mm:ss.ff");
//                issue.Lines.Rate = 1;
//                issue.Comments = "User:" + inputDTO.Username;


//                if (issue.Add() == 0)
//                {
//                    Console.WriteLine(issueDocNum + " worked");
//                    if (inputDTO.BinAbsEntry == defBin)
//                        return true;
//                    else if (InsertStockTranfer(EBSU, new StockTransferDTO(inputDTO.ItemCode, inputDTO.UoMEntry, inputDTO.Quantity, inputDTO.FromWhsCode, defBin, inputDTO.WhsCode, inputDTO.BinAbsEntry, inputDTO.Username, inputDTO.UserRef)))
//                        return true;
//                }
//                Logger.Log(issueDocNum + EBSU.GetLastErrorDescription());
//                return false;
//            }
//            catch (Exception ex)
//            {
//                Logger.Log(ex.Message);
//                return false;
//            }
//        }
//        public bool PoGoodReceipt(Company company, PoHeaderDTO inputDTO)
//        {
//            Documents receiptProd = (Documents)company.GetBusinessObject(BoObjectTypes.oPurchaseDeliveryNotes);

//            foreach (var line in inputDTO.Lines)
//            {
//                _documentService.AddItemQtyOfDocInReceipt(_documentService.GetDoc(BoObjectTypes.oPurchaseOrders, inputDTO.DocEntry), receiptProd, line.Item.ItemCode, line.Quantity, 0);
//            }

//            _documentService.Add(receiptProd);

//            return false;
//        }

//        public bool InventoryGenExit(Company EBSU, InventoryEntryExitDTO inputDTO)
//        {
//            SAPbobsCOM.Documents issue = (Documents)EBSU.GetBusinessObject(BoObjectTypes.oInventoryGenExit);
//            try
//            {
//                int issueDocNum = issue.DocNum;

//                // Add paramaters to issue
//                issue.Lines.ItemCode = inputDTO.ItemCode;
//                issue.Lines.Quantity = inputDTO.Quantity;
//                issue.Lines.WarehouseCode = inputDTO.WhsCode;
//                issue.Lines.UoMEntry = inputDTO.UoMEntry;
//                // To bin management
//                issue.Lines.BinAllocations.BinAbsEntry = inputDTO.BinAbsEntry;
//                issue.Lines.BinAllocations.Quantity = inputDTO.Quantity;
//                // Other settings
//                issue.Reference2 = DateTime.Now.ToString("HH:mm:ss.ff");
//                issue.Lines.Rate = 1;
//                issue.Comments = inputDTO.UserRef + ", User:" + inputDTO.Username;


//                if (issue.Add() == 0)
//                {
//                    Console.WriteLine(issueDocNum + " worked");
//                    return true;
//                }
//                Logger.Log(issueDocNum + EBSU.GetLastErrorDescription());
//                return false;
//            }
//            catch (Exception ex)
//            {
//                Logger.Log(ex.Message);
//                return false;
//            }
//        }


//        public int GetDefaultBinOfWhs(Company EBSU, string whsCode)
//        {
//            int binAbs = 0;
//            try
//            {
//                SAPbobsCOM.Recordset Rset = (Recordset)EBSU.GetBusinessObject(BoObjectTypes.BoRecordset);

//                Rset.DoQuery(string.Format(SqlQueriesHelper.Instance.GetSqlQuery(ServiceChoice.TransferAndroidService, "getDefaultBin"), whsCode));
//                Rset.MoveFirst();
//                Console.WriteLine(Rset.Fields.Item(0).Value);
//                binAbs = Convert.ToInt32(Rset.Fields.Item(0).Value);

//            }
//            catch (Exception ex)
//            {
//                Logger.Log(ex.Message);
//            }
//            return binAbs;
//        }

//        //   ****   Interactions with the table OIBQ (Bin Accumulator table || item, bin, qty)   ****   


//        public bool IsBin(Company EBSU, string binCode)
//        {
//            List<string> whsCodes = _achatAutomatiseService.RetournerListeOWHS_Wharehouses(EBSU).Select(x => x.WharehouseCode).ToList();
//            foreach (string code in whsCodes)
//            {
//                if (binCode.StartsWith(code))
//                {
//                    return true;
//                }
//            }
//            return false;
//        }
//        public List<GenericQuantityDTO> GetQuantityByGeneric(Company EBSU, string code)
//        {

//            if (IsBin(EBSU, code)) { return GetItemsForBin(EBSU, code); }
//            return GetBinsForItem(EBSU, code);
//        }
//        public List<GenericQuantityDTO> GetBinsForItem(Company EBSU, string code)
//        {
//            List<GenericQuantityDTO> genericQuantityDTOs = new List<GenericQuantityDTO>();
//            try
//            {
//                SAPbobsCOM.Recordset Rset = (Recordset)EBSU.GetBusinessObject(BoObjectTypes.BoRecordset);
//                Rset.DoQuery(string.Format(SqlQueriesHelper.Instance.GetSqlQuery(ServiceChoice.TransferAndroidService, "getAllBinForItem"), code));
//                for (int i = 0; i < Rset.RecordCount; i++)
//                {
//                    BinDTO bin = new BinDTO(Convert.ToInt32(Rset.Fields.Item(0).Value), Rset.Fields.Item(1).Value.ToString(), Rset.Fields.Item(2).Value.ToString());//getBinDto(code)
//                    double quantity = Convert.ToDouble(Rset.Fields.Item(3).Value);
//                    genericQuantityDTOs.Add(new GenericQuantityDTO(bin, quantity, "bin"));
//                    Rset.MoveNext();
//                }
//            }
//            catch (Exception ex)
//            {
//                Logger.Log(ex.Message);
//            }

//            return genericQuantityDTOs;
//        }

//        public List<BinDTO> GetAllBins(Company EBSU)
//        {
//            List<BinDTO> bins = new List<BinDTO>();
//            try
//            {
//                SAPbobsCOM.Recordset Rset = (Recordset)EBSU.GetBusinessObject(BoObjectTypes.BoRecordset);

//                Rset.DoQuery(SqlQueriesHelper.Instance.GetSqlQuery(ServiceChoice.TransferAndroidService, "getAllBins"));
//                Rset.MoveFirst();
//                for (int i = 0; i < Rset.RecordCount; i++)
//                {
//                    bins.Add(new BinDTO(Convert.ToInt32(Rset.Fields.Item(0).Value), Rset.Fields.Item(1).Value.ToString(), Rset.Fields.Item(2).Value.ToString()));
//                    Rset.MoveNext();
//                }



//            }
//            catch (Exception ex)
//            {
//                Logger.Log(ex.Message);
//            }
//            return bins;
//        }

//        public string GetPoLastActionByItem(Company EBSU, string baseAbsEnt, string itemCode)
//        {
//            string lastAction = "";
//            try
//            {
//                SAPbobsCOM.Recordset Rset = (Recordset)EBSU.GetBusinessObject(BoObjectTypes.BoRecordset);

//                string query = string.Format(SqlQueriesHelper.Instance.GetSqlQuery(ServiceChoice.TransferAndroidService, "getPoLastActionByItem"), baseAbsEnt, itemCode);
//                Rset.DoQuery(query);
//                Rset.MoveFirst();
//                lastAction = Rset.Fields.Item("Doc Type").Value.ToString();

//            }
//            catch (Exception ex)
//            {
//                Logger.Log(ex.Message);
//            }
//            return lastAction;
//        }

//        public int GetQTYinBinForItem(Company EBSU, string itemCode, string binCode)
//        {
//            int qty = 0;
//            try
//            {
//                SAPbobsCOM.Recordset Rset = (Recordset)EBSU.GetBusinessObject(BoObjectTypes.BoRecordset);

//                Rset.DoQuery(string.Format(SqlQueriesHelper.Instance.GetSqlQuery(ServiceChoice.TransferAndroidService, "getQTYForOneItemInBin"), binCode, itemCode));
//                Rset.MoveFirst();
//                qty = Convert.ToInt32(Rset.Fields.Item(0).Value);

//            }
//            catch (Exception ex)
//            {
//                Logger.Log(ex.Message);
//            }
//            return qty;
//        }

//        //Get items in a bin with the code
//        public List<GenericQuantityDTO> GetItemsForBin(Company EBSU, string code)
//        {
//            List<GenericQuantityDTO> genericQuantityDTOs = new List<GenericQuantityDTO>();
//            try
//            {
//                SAPbobsCOM.Recordset Rset = (Recordset)EBSU.GetBusinessObject(BoObjectTypes.BoRecordset);

//                Rset.DoQuery(string.Format(SqlQueriesHelper.Instance.GetSqlQuery(ServiceChoice.TransferAndroidService, "getAllItemsInBin"), code));
//                for (int i = 0; i < Rset.RecordCount; i++)
//                {
//                    ItemDTO item = new ItemDTO(Rset.Fields.Item(0).Value.ToString(), Rset.Fields.Item(1).Value.ToString());
//                    double quantity = Convert.ToDouble(Rset.Fields.Item(2).Value);
//                    genericQuantityDTOs.Add(new GenericQuantityDTO(item, quantity, "item"));
//                    Rset.MoveNext();
//                }

//            }
//            catch (Exception ex)
//            {
//                Logger.Log(ex.Message);
//            }
//            return genericQuantityDTOs;

//        }


//        //   ****   Get something by their code   ****   


//        public BinDTO GetBinDTO(Company EBSU, string binCode)
//        {
//            BinDTO bin = new BinDTO();

//            try
//            {
//                SAPbobsCOM.Recordset Rset = (Recordset)EBSU.GetBusinessObject(BoObjectTypes.BoRecordset);
//                Rset.DoQuery(string.Format(SqlQueriesHelper.Instance.GetSqlQuery(ServiceChoice.TransferAndroidService, "getBinWithCode"), binCode));
//                Rset.MoveFirst();
//                if (!Rset.Fields.Item(0).Value.ToString().ToUpper().Equals("NULL"))
//                {
//                    bin = new BinDTO(
//                        int.Parse(Rset.Fields.Item("AbsEntry").Value.ToString()),
//                        Rset.Fields.Item("BinCode").Value.ToString(),
//                        Rset.Fields.Item("WhsCode").Value.ToString()
//                    );
//                }
//            }
//            catch (Exception ex)
//            {
//                Logger.Log(ex.Message);
//            }
//            return bin;
//        }
//        public ItemDTO GetItemDTO(Company EBSU, string itemCode)
//        {
//            ItemDTO item = new ItemDTO();

//            try
//            {
//                SAPbobsCOM.Recordset Rset = (Recordset)EBSU.GetBusinessObject(BoObjectTypes.BoRecordset);
//                Rset.DoQuery(string.Format(SqlQueriesHelper.Instance.GetSqlQuery(ServiceChoice.TransferAndroidService, "getItemWithCode"), itemCode));
//                Rset.MoveFirst();
//                if (!Rset.Fields.Item(0).Value.ToString().ToUpper().Equals("NULL"))
//                {
//                    item = new ItemDTO(
//                        Rset.Fields.Item("ItemCode").Value.ToString(),
//                        Rset.Fields.Item("ItemName").Value.ToString()
//                    );
//                }
//            }
//            catch (Exception ex)
//            {
//                Logger.Log(ex.Message);
//            }
//            return item;
//        }
//        public BinDTO GetGenericBinOfWhs(Company EBSU, string whsCode, string suffix) // Suffix will be '0' or 'WIP'
//        {
//            string binCode = whsCode + "-" + suffix;
//            return GetBinDTO(EBSU, binCode);
//        }
//        public List<string> GetAllBinCodes(Company EBSU)
//        {
//            List<string> binCodes = new List<string>();
//            try
//            {
//                SAPbobsCOM.Recordset Rset = (Recordset)EBSU.GetBusinessObject(BoObjectTypes.BoRecordset);
//                Rset.DoQuery(SqlQueriesHelper.Instance.GetSqlQuery(ServiceChoice.TransferAndroidService, "getAllBinCodes"));
//                for (int i = 0; i < Rset.RecordCount; i++)
//                {
//                    binCodes.Add(Rset.Fields.Item(0).Value.ToString());
//                    Rset.MoveNext();
//                }
//            }
//            catch (Exception ex)
//            {
//                Logger.Log(ex.Message);
//            }

//            return binCodes;
//        }
//        public List<UomDTO> GetUoms(Company EBSU, string itemCode, string defaultUomType = "I")
//        {
//            // defaultUomType will be 'P' (Purchased), 'I' (Inventory), 'S' (Sales)
//            List<UomDTO> uoms = new List<UomDTO>();

//            try
//            {
//                SAPbobsCOM.Recordset Rset = (Recordset)EBSU.GetBusinessObject(BoObjectTypes.BoRecordset);
//                // getUomWithItemCode will get all the used uom for an itemcode, sort them so that the type 'defaultUomType' will be at first and put the default uom of type 'defaultUomType' of the item at first
//                Rset.DoQuery(string.Format(SqlQueriesHelper.Instance.GetSqlQuery(ServiceChoice.TransferAndroidService, "getUomWithItemCode"), itemCode, defaultUomType.ToUpper()));
//                Rset.MoveFirst();
//                while (!Rset.EoF)
//                {
//                    if (!Rset.Fields.Item(0).Value.ToString().ToUpper().Equals("NULL"))
//                    {
//                        uoms.Add(new UomDTO(
//                            int.Parse(Rset.Fields.Item(0).Value.ToString()),
//                            Rset.Fields.Item(1).Value.ToString(),
//                            Rset.Fields.Item(4).Value.ToString(),
//                            Convert.ToDouble(Rset.Fields.Item(2).Value),
//                            Convert.ToDouble(Rset.Fields.Item(3).Value)
                            
//                        ));
//                    }
//                    Rset.MoveNext();
//                }
//            }
//            catch (Exception ex)
//            {
//                Logger.Log(ex.Message);
//            }

//            // Select only distinct uom. It will remove the multiples in type = 'P', 'S' and 'I' in ITM12 table

//            uoms = uoms.GroupBy(x => x.UomAbsEntry).Select(y => y.First()).ToList();

//            return uoms;
//        }

//        public string GetLastUserRef(Company EBSU, string itemCode, string binCode)
//        {
//            SAPbobsCOM.Recordset Rset = (Recordset)EBSU.GetBusinessObject(BoObjectTypes.BoRecordset);
//            Rset.DoQuery(string.Format(SqlQueriesHelper.Instance.GetSqlQuery(ServiceChoice.TransferAndroidService, "getLastUserRefWithItemBin"), itemCode.ToUpper(), binCode));

//            if (Rset.Fields.Item(0).Value.ToString().ToUpper().Equals("NULL"))
//                return ""; // Return no result

//            foreach (string v in Rset.Fields.Item(0).Value.ToString().Split(","))
//            {
//                string[] s = v.Split(":");
//                if (s[0].Equals("UserRef"))
//                    return s[1];
//            }
//            return "";
//        }

//        //   ****   Interactions with the Purchase Orders   ****   

//        public List<PoHeaderDTO> GetPurchaseOrders(Company EBSU, int lastNbDays, string whsCode)
//        {
//            int maxDays = 365;

//            List<PoHeaderDTO> pos = new List<PoHeaderDTO>();
//            SAPbobsCOM.Recordset Rset = (Recordset)EBSU.GetBusinessObject(BoObjectTypes.BoRecordset);
//            Rset.DoQuery(string.Format(SqlQueriesHelper.Instance.GetSqlQuery(ServiceChoice.TransferAndroidService, "getPoBetweenDates"), DateTime.Now.AddDays(-lastNbDays).ToString("yyyy-MM-dd"), DateTime.Now.AddDays(maxDays).ToString("yyyy-MM-dd"), whsCode));

//            Rset.MoveFirst();
//            while (!Rset.EoF)
//            {
//                if (!Rset.Fields.Item(0).Value.ToString().ToUpper().Equals("NULL"))
//                {
//                    pos.Add(new PoHeaderDTO()
//                    {
//                        DocEntry = int.Parse(Rset.Fields.Item(0).Value.ToString()),
//                        DocNum = int.Parse(Rset.Fields.Item(1).Value.ToString()),
//                        DocDate = DateTime.Parse(Rset.Fields.Item(2).Value.ToString()),
//                        DocDueDate = DateTime.Parse(Rset.Fields.Item(3).Value.ToString()),
//                        CardCode = Rset.Fields.Item(4).Value.ToString(),
//                        CardName = Rset.Fields.Item(5).Value.ToString(),
//                        NumAtCard = Rset.Fields.Item(6).Value.ToString(),
//                        SlpName = Rset.Fields.Item(7).Value.ToString(),
//                        DocStatusOpen = PoHeaderDTO.ConvertStatus(char.Parse(Rset.Fields.Item(8).Value.ToString()))
//                    });
//                }
//                Rset.MoveNext();
//            }

//            // Order by the closest
//            DateTime now = DateTime.Now;
//            return pos.OrderBy(n => (now - n.DocDueDate).Duration()).ToList();
//        }

//        public PoHeaderDTO GetFullPurchaseOrder(Company EBSU, int docEntry)
//        {
//            PoHeaderDTO purchaseOrder = new PoHeaderDTO();

//            SAPbobsCOM.Documents issue = (Documents)EBSU.GetBusinessObject(BoObjectTypes.oPurchaseOrders);
//            if (!issue.GetByKey(docEntry))
//            {
//                Logger.Log("OPOR " + docEntry + " not found");
//                return null;
//            }
//            try
//            {
//                purchaseOrder = new PoHeaderDTO()
//                {
//                    DocEntry = issue.DocEntry,
//                    DocNum = issue.DocNum,
//                    DocDate = issue.DocDate,
//                    DocDueDate = issue.DocDueDate,
//                    CardCode = issue.CardCode,
//                    CardName = issue.CardName,
//                    NumAtCard = issue.NumAtCard,
//                    SlpName = GetSlpName(EBSU, issue.SalesPersonCode),
//                    DocStatusOpen = PoHeaderDTO.ConvertStatus(((int)issue.DocumentStatus))
//                };
//                for (int i = 0; i < issue.Lines.Count; i++)
//                {
//                    issue.Lines.SetCurrentLine(i);
//                    Console.WriteLine(issue.Lines.BarCode);
//                    purchaseOrder.Lines.Add(new PoLineDTO()
//                    {
//                        IsPlaced = EnumPlaced.NotPlaced,
//                        Item = new ItemDTO(issue.Lines.ItemCode, issue.Lines.ItemDescription),
//                        Quantity = double.Parse(issue.Lines.Quantity.ToString()),
//                        WhsCode = issue.Lines.WarehouseCode,
//                        LineStatusOpen = PoLineDTO.ConvertStatus((char)issue.Lines.LineStatus),
//                        UomAbsEntry = issue.Lines.UoMEntry,
//                        LineNum = issue.Lines.LineNum,
//                        BarCode = issue.Lines.BarCode
//                    });
//                }
//            }
//            catch (System.Runtime.InteropServices.COMException ex)
//            {
//                Logger.Log(ex.Message);
//            }
//            return purchaseOrder;
//        }

//        public int GetPoByNumAtCard(Company EBSU, string search)
//        {
//            SAPbobsCOM.Recordset Rset = (Recordset)EBSU.GetBusinessObject(BoObjectTypes.BoRecordset);
//            Rset.DoQuery(string.Format(SqlQueriesHelper.Instance.GetSqlQuery(ServiceChoice.TransferAndroidService, "searchDocEntryPo"), search));

//            if (Rset.Fields.Item(0).Value.ToString().ToUpper().Equals("NULL"))
//                return 0; // Return no result

//            return int.Parse(Rset.Fields.Item(0).Value.ToString());
//        }

//        public string GetSlpName(Company EBSU, int slpCode)
//        {
//            SAPbobsCOM.Recordset Rset = (Recordset)EBSU.GetBusinessObject(BoObjectTypes.BoRecordset);
//            Rset.DoQuery(string.Format(SqlQueriesHelper.Instance.GetSqlQuery(ServiceChoice.TransferAndroidService, "getSlpNameFromCode"), slpCode));

//            if (Rset.Fields.Item(0).Value.ToString().ToUpper().Equals("NULL"))
//                return null; // Return no result

//            return Rset.Fields.Item(0).Value.ToString();
//        }

//        public void InsertScanEntry(ScanEntry entry)
//        {
//            using SYSInvContext context = new SYSInvContext();

//            context.ScanEntries.Add(new EBSUStandardLibrary.Models.SystemInventaireModels.ScanEntry()
//            {
//                UserName = entry.UserName, ItemCode = entry.ItemCode, Convertion = entry.Convertion,
//                ItemName = entry.ItemName, LocalisationCode = entry.LocalisationCode, QtyOnHand = entry.QtyOnHand,
//                Uom = entry.Uom, WhsCode = entry.WhsCode
//            });

//                context.SaveChanges();

//        }

//        public List<ScanEntry> GetScanEntriesForBin(string binCode)
//        {
//            using SYSInvContext context = new SYSInvContext();

//            return context.ScanEntries.Where(x=>x.LocalisationCode==binCode).Select(entry => new ScanEntry()
//            {
//                UserName = entry.UserName,
//                ItemCode = entry.ItemCode,
//                Convertion = Convert.ToDecimal(entry.Convertion),
//                ItemName = entry.ItemName,
//                LocalisationCode = entry.LocalisationCode,
//                QtyOnHand = Convert.ToDecimal(entry.QtyOnHand),
//                Uom = entry.Uom,
//                WhsCode = entry.WhsCode,
//                CreateDate = entry.CreateDate
//            }).ToList();
//        }

//        public List<ScanEntry> GetScanEntriesForItem(string itemCode)
//        {
//            using SYSInvContext context = new SYSInvContext();

//            return context.ScanEntries.Where(x => x.ItemCode == itemCode).Select(entry => new ScanEntry()
//            {
//                UserName = entry.UserName,
//                ItemCode = entry.ItemCode,
//                Convertion = Convert.ToDecimal(entry.Convertion),
//                ItemName = entry.ItemName,
//                LocalisationCode = entry.LocalisationCode,
//                QtyOnHand = Convert.ToDecimal(entry.QtyOnHand),
//                Uom = entry.Uom,
//                WhsCode = entry.WhsCode,
//                CreateDate = entry.CreateDate
//            }).ToList();
//        }
//    }
//}
