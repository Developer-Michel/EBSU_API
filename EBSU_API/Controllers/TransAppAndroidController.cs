//using System.Diagnostics;
//using EBSU_API.Helpers;
//using EBSU_API.Services.Interface;
//using EBSUStandardLibrary.MDL;
//using EBSUStandardLibrary.MDL.DataStructure;
//using EBSUStandardLibrary.MDL.PurchaseOrderEntities;
//using EBSUStandardLibrary.MDL.StockTransferEntities;
//using EBSUStandardLibrary.Models.DataWareHouseModels;
//using EBSUStandardLibrary.Services.SapReadServices.Item.Interface;
//using EBSUStandardLibrary.Utilities.Helper;
//using Microsoft.AspNetCore.Mvc;
//using Newtonsoft.Json;
//using SAPbobsCOM;
//using System.Text.RegularExpressions;

//namespace EBSU_API.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class TransAppAndroidController : ControllerBase,IDisposable
//    {
//        //  ****   All Posts : StockTransferDTO, InventoryGenEntry/Exit   ****
//        private readonly ITransferAndroidService _transferAndroidService;
//        private readonly IAchatAutomatiseService _achatAutomatiseService;
//        private readonly IOuomService _ouomService;
//        private Company EBSU;
//        private readonly CustomCompany connectionCompany;
//        public TransAppAndroidController(ITransferAndroidService transferAndroidService, IAchatAutomatiseService achatAutomatiseService, ConnectionFactory connectionFactory, IOuomService ouomService)
//        {
//            _transferAndroidService = transferAndroidService;
//            _achatAutomatiseService = achatAutomatiseService;
//            _ouomService = ouomService;
//            connectionCompany = connectionFactory.GetLooseCompany();
//            EBSU = connectionCompany.company;
//            Debug.WriteLine(connectionCompany.userName+ " is used by transapp");
//        }

//        [HttpPost]
//        [Route("InsertStockTransfer")]
//        public IActionResult InsertStockTransfer([FromBody] StockTransferDTO StockTransfer)
//        {
//            var settings = new JsonSerializerSettings();
//            settings.TypeNameHandling = TypeNameHandling.Objects;


//            return Ok(JsonConvert.SerializeObject(_transferAndroidService.InsertStockTranfer(EBSU, StockTransfer), Formatting.Indented, settings));
//        }
//        [HttpPost]
//        [Route("InventoryGenEntry")]
//        public IActionResult InventoryGenEntry([FromBody] InventoryEntryExitDTO entry)
//        {

//            var settings = new JsonSerializerSettings();
//            settings.TypeNameHandling = TypeNameHandling.Objects;
//            return Ok(JsonConvert.SerializeObject(_transferAndroidService.InventoryGenEntry(EBSU, entry), Formatting.Indented, settings));
//        }
//        [HttpPost]
//        [Route("InventoryGenExit")]
//        public IActionResult InventoryGenExit([FromBody] InventoryEntryExitDTO exit)
//        { // UserRef not needed in InventoryEntryExitDTO

//            var settings = new JsonSerializerSettings();
//            settings.TypeNameHandling = TypeNameHandling.Objects;
//            return Ok(JsonConvert.SerializeObject(_transferAndroidService.InventoryGenExit(EBSU, exit), Formatting.Indented, settings));
//        }
//        [HttpPost]
//        [Route("PoGoodReceipt")]
//        public IActionResult PoGoodReceipt([FromBody] PoHeaderDTO entry)
//        {

//            var settings = new JsonSerializerSettings();
//            settings.TypeNameHandling = TypeNameHandling.Objects;
//            return Ok(JsonConvert.SerializeObject(_transferAndroidService.PoGoodReceipt(EBSU, entry), Formatting.Indented, settings));
//        }
//        //  ****   Get all  ****   

//        [HttpGet]
//        [Route("GetWhs")]
//        public IActionResult GetWarehouses()
//        {
       
//            Debug.WriteLine("using to get whs");
//            var settings = new JsonSerializerSettings();
//            settings.TypeNameHandling = TypeNameHandling.Objects;
//            return Ok(JsonConvert.SerializeObject(_achatAutomatiseService.RetournerListeOWHS_Wharehouses(EBSU).Where(y => Regex.IsMatch(y.WharehouseCode, "[A-Z]")).Select(x => new WhsDTO(x.WharehouseCode, x.WharehouseName)).ToList(), Formatting.Indented, settings));
//        }
//        [HttpGet]
//        [Route("GetAllItems")]
//        public ActionResult GetAllItems()
//        {

//            var settings = new JsonSerializerSettings();
//            settings.TypeNameHandling = TypeNameHandling.Objects;
//            return Ok(JsonConvert.SerializeObject(_transferAndroidService.GetAllItems(EBSU), Formatting.Indented, settings));
//        }

//        //   ****   Interactions with the table OIBQ (Bin Accumulator table || item, bin, qty)   ****   

//        [HttpGet]
//        [Route("IsBin/{binCode}")]
//        public IActionResult IsBin(string binCode)
//        {
          

//            return Ok(_transferAndroidService.IsBin(EBSU, binCode));
//        }
//        [HttpGet]
//        [Route("getAllBinCodes")]
//        public IActionResult GetAllBinCodes()
//        {

//            var settings = new JsonSerializerSettings();
//            settings.TypeNameHandling = TypeNameHandling.Objects;
//            return Ok(JsonConvert.SerializeObject(_transferAndroidService.GetAllBinCodes(EBSU), Formatting.Indented, settings));
//        }
//        //get quantity by item for givin bin x or by bin for given item x
//        [HttpGet]
//        [Route("GetQtyByT/{binOrItemCode}")]
//        public IActionResult GetQtyByT(string binOrItemCode)
//        {

//            var settings = new JsonSerializerSettings();
//            settings.TypeNameHandling = TypeNameHandling.Objects;
//            return Ok(JsonConvert.SerializeObject(_transferAndroidService.GetQuantityByGeneric(EBSU, binOrItemCode), Formatting.Indented, settings));
//        }
//        [HttpGet]
//        [Route("GetItemsByBin/{binCode}")]
//        public IActionResult GetQtyByBin(string binCode)
//        {

//            var settings = new JsonSerializerSettings();
//            settings.TypeNameHandling = TypeNameHandling.Objects;
//            return Ok(JsonConvert.SerializeObject(_transferAndroidService.GetItemsForBin(EBSU, binCode), Formatting.Indented, settings));
//        }
//        [HttpGet]
//        [Route("GetBinsByItem/{itemCode}")]
//        public IActionResult GetBinsByItem(string itemCode)
//        {


//            var settings = new JsonSerializerSettings();
//            settings.TypeNameHandling = TypeNameHandling.Objects;
//            return Ok(JsonConvert.SerializeObject(_transferAndroidService.GetBinsForItem(EBSU, itemCode), Formatting.Indented, settings));

//        }

//        //   ****   Get something by their code   ****   

//        [HttpGet]
//        [Route("GetBinByCode/{code}")]
//        public IActionResult GetBinByCode(string code)
//        {

//            var settings = new JsonSerializerSettings();
//            settings.TypeNameHandling = TypeNameHandling.Objects;
//            return Ok(JsonConvert.SerializeObject(_transferAndroidService.GetBinDTO(EBSU, code), Formatting.Indented, settings));
//        }
//        [HttpGet]
//        [Route("GetItemByCode/{code}")]
//        public IActionResult GetItemByCode(string code)
//        {
            

//            var settings = new JsonSerializerSettings();
//            settings.TypeNameHandling = TypeNameHandling.Objects;
//            return Ok(JsonConvert.SerializeObject(_transferAndroidService.GetItemDTO(EBSU, code), Formatting.Indented, settings));
//        }
//        [HttpGet] // Suffix will be 'WIP' or '0'
//        [Route("GetGenericBinOfWhs/{whsCode}/{suffix}")]
//        public IActionResult GetGenericBinOfWhs(string whsCode)
//        {
           

//            var settings = new JsonSerializerSettings();
//            settings.TypeNameHandling = TypeNameHandling.Objects;
//            return Ok(JsonConvert.SerializeObject(_transferAndroidService.GetItemsForBin(EBSU, whsCode), Formatting.Indented, settings));
//        }
//        [HttpGet] // Suffix is optional. If none, it will get the Uoms for the Inventory at first
//        [Route("GetUomsByItemCode/{itemCode}/{suffix?}")]
//        public IActionResult GetUomsByItemCode(string itemCode, string suffix = "P")
//        {

//            return Ok(_ouomService.GetAllUomForItemWithType(itemCode, suffix));
//        }
//        [HttpGet] //return 0 if item with given code does not exist in this specific bin
//        [Route("GetQTYInBinForItem/{itemCode}/{binCode}")]
//        public IActionResult GetQTYInBinForItem(string itemCode, string binCode)
//        {
          

//            var settings = new JsonSerializerSettings();
//            settings.TypeNameHandling = TypeNameHandling.Objects;
//            return Ok(JsonConvert.SerializeObject(_transferAndroidService.GetQTYinBinForItem(EBSU, itemCode, binCode), Formatting.Indented, settings));


//        }

//        [HttpGet]
//        [Route("GetAllBins")]
//        public IActionResult GetAllBins()
//        {
            

//            var settings = new JsonSerializerSettings();
//            settings.TypeNameHandling = TypeNameHandling.Objects;
//            return Ok(JsonConvert.SerializeObject(_transferAndroidService.GetAllBins(EBSU), Formatting.Indented, settings));
//        }


//        [HttpGet]
//        [Route("GetDefaultBinOfWhs/{whscode}")]
//        public IActionResult GetDefaultBinOfWhs(string whsCode)
//        {
           

//            var settings = new JsonSerializerSettings();
//            settings.TypeNameHandling = TypeNameHandling.Objects;
//            return Ok(JsonConvert.SerializeObject(_transferAndroidService.GetDefaultBinOfWhs(EBSU, whsCode), Formatting.Indented, settings));
//        }
//        [HttpGet]
//        [Route("IsBinEmpty/{binCode}")]
//        public IActionResult IsBinEmpty(string binCode)
//        {
            

//            var settings = new JsonSerializerSettings();
//            settings.TypeNameHandling = TypeNameHandling.Objects;
//            return Ok(JsonConvert.SerializeObject(_transferAndroidService.IsBinEmpty(EBSU, binCode), Formatting.Indented, settings));
//        }

//        [HttpGet]
//        [Route("GetLastUserRef/{itemCode}/{binCode}")]
//        public IActionResult GetLastUserRef(string itemCode, string binCode)
//        {
            

//            var settings = new JsonSerializerSettings();
//            settings.TypeNameHandling = TypeNameHandling.Objects;
//            return Ok(JsonConvert.SerializeObject(_transferAndroidService.GetLastUserRef(EBSU, itemCode, binCode), Formatting.Indented, settings));
//        }

//        //   ****   Interactions with the Purchase Orders   ****   

//        [HttpGet]
//        [Route("GetPurchaseOrders/{whsCode}/{lastNbDays}")]
//        public IActionResult GetPurchaseOrders(string whsCode, int lastNbDays)
//        {
         

//            var settings = new JsonSerializerSettings();
//            settings.TypeNameHandling = TypeNameHandling.Objects;
//            return Ok(JsonConvert.SerializeObject(_transferAndroidService.GetPurchaseOrders(EBSU, lastNbDays, whsCode), Formatting.Indented, settings));
//        }

//        [HttpGet]
//        [Route("GetFullPurchaseOrder/{docEntry}")]
//        public IActionResult GetFullPurchaseOrder(int docEntry)
//        {
           

//            var settings = new JsonSerializerSettings();
//            settings.TypeNameHandling = TypeNameHandling.Objects;
//            return Ok(JsonConvert.SerializeObject(_transferAndroidService.GetFullPurchaseOrder(EBSU, docEntry), Formatting.Indented, settings));
//        }

//        [HttpGet]
//        [Route("GetPoByNumAtCard/{search}")]
//        public IActionResult GetPoByNumAtCard(string search)
//        {
          

//            var settings = new JsonSerializerSettings();
//            settings.TypeNameHandling = TypeNameHandling.Objects;
//            return Ok(JsonConvert.SerializeObject(_transferAndroidService.GetPoByNumAtCard(EBSU, search), Formatting.Indented, settings));
//        }

//        [HttpGet]
//        [Route("" +
//               "GetPoLastActionByItem" +
//               "/{BaseAbsEnt}/{ItemCode}")]
//        public IActionResult GetPoLastActionByItem(string BaseAbsEnt, string ItemCode)
//        {
            

//            return Ok(JsonConvert.SerializeObject(_transferAndroidService.GetPoLastActionByItem(EBSU, BaseAbsEnt, ItemCode), Formatting.Indented, new JsonSerializerSettings()));
//        }
//        [HttpPost]
//        [Route("InsertScanEntry")]
//        public IActionResult InsertScanEntry([FromBody] ScanEntry value)
//        {
//            MethodResponse<IActionResult> result = new MethodResponse<IActionResult>();
//            try
//            {
                
//                _transferAndroidService.InsertScanEntry(value);
//                result = new MethodResponse<IActionResult>(true, HttpWebResponseHelper.CreateGoodHttpResponse());
//                return result.ResponseObject;
//            }
//            catch (Exception e)
//            {
//                result = new MethodResponse<IActionResult>(false, HttpWebResponseHelper.CreateBadHttpResponse(e));
//                return result.ResponseObject;
//            }
//            finally
//            {
//                UserHelper.SaveUserAction(new UserHistory() { AppName = "MIC", Definition = $"insertscan {value.ItemCode}   Comment: {result.ResponseMessage}", Succeed = result.Succeed});

//            }
//        }
//        [HttpGet]
//        [Route("GetScanEntriesForBin/{binCode}")]
//        public IActionResult GetScanEntriesForBin(string binCode)
//        {
//            List<ScanEntry> scans = _transferAndroidService.GetScanEntriesForBin(binCode);
//            return Ok(WebHelper.Instance.SerializeObject(scans));
//        }
//        [HttpGet]
//        [Route("GetScanEntriesForItem/{itemCode}")]
//        public IActionResult GetScanEntriesForItem(string itemCode)
//        {
//            List<ScanEntry> scans = _transferAndroidService.GetScanEntriesForItem(itemCode);
//            return Ok(WebHelper.Instance.SerializeObject(scans));
//        }
//        public void Dispose()
//        {
//            // need to alway test if disposing pass else reallocations could occur during Finalize pass
//            // also good practice to test resource was created
//            connectionCompany.Dispose();
//        }
//    }
//}
