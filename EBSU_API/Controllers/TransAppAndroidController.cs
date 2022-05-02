using EBSU_API.Services;
using EBSUStandardLibrary;
using EBSUStandardLibrary.MDL.StockTransferEntities;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using EBSU_API.Helpers;
using EBSU_API.Models.DataWareHouseModels;
using EBSU_API.Services.SapDocServices.SapDocLinesServices;
using EBSUStandardLibrary.MDL;
using EBSUStandardLibrary.MDL.DataStructure;
using EBSUStandardLibrary.MDL.PurchaseOrderEntities;
using EBSUStandardLibrary.Utilities.Helper;
using SAPbobsCOM;

namespace EBSU_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransAppAndroidController : Controller
    {
        //  ****   All Posts : StockTransferDTO, InventoryGenEntry/Exit   ****

        [HttpPost]
        [Route("InsertStockTransfer")]
        public IActionResult InsertStockTransfer([FromBody] StockTransferDTO StockTransfer)
        {
            var settings = new JsonSerializerSettings();
            settings.TypeNameHandling = TypeNameHandling.Objects;

            using CustomCompany connectionCompany = ConnectionFactory.Instance.GetLooseCompany();
            Company company = connectionCompany.company;
            return Ok(JsonConvert.SerializeObject(TransferAndroidService.Instance.InsertStockTranfer(company, StockTransfer), Formatting.Indented, settings));
        }
        [HttpPost]
        [Route("InventoryGenEntry")]
        public IActionResult InventoryGenEntry([FromBody] InventoryEntryExitDTO entry)
        {
            using CustomCompany connectionCompany = ConnectionFactory.Instance.GetLooseCompany();
            Company EBSU = connectionCompany.company;

            var settings = new JsonSerializerSettings();
            settings.TypeNameHandling = TypeNameHandling.Objects;
            return Ok(JsonConvert.SerializeObject(TransferAndroidService.Instance.InventoryGenEntry(EBSU, entry), Formatting.Indented, settings));
        }
        [HttpPost]
        [Route("InventoryGenExit")]
        public IActionResult InventoryGenExit([FromBody] InventoryEntryExitDTO exit)
        { // UserRef not needed in InventoryEntryExitDTO
            using CustomCompany connectionCompany = ConnectionFactory.Instance.GetLooseCompany();
            Company EBSU = connectionCompany.company;

            var settings = new JsonSerializerSettings();
            settings.TypeNameHandling = TypeNameHandling.Objects;
            return Ok(JsonConvert.SerializeObject(TransferAndroidService.Instance.InventoryGenExit(EBSU, exit), Formatting.Indented, settings));
        }
        [HttpPost]
        [Route("PoGoodReceipt")]
        public IActionResult PoGoodReceipt([FromBody] PoHeaderDTO entry)
        {
            using CustomCompany connectionCompany = ConnectionFactory.Instance.GetLooseCompany();
            Company EBSU = connectionCompany.company;

            var settings = new JsonSerializerSettings();
            settings.TypeNameHandling = TypeNameHandling.Objects;
            return Ok(JsonConvert.SerializeObject(TransferAndroidService.Instance.PoGoodReceipt(EBSU, entry), Formatting.Indented, settings));
        }
        //  ****   Get all  ****   

        [HttpGet]
        [Route("GetWhs")]
        public IActionResult GetWarehouses()
        {
            using CustomCompany connectionCompany = ConnectionFactory.Instance.GetLooseCompany();
            Company EBSU = connectionCompany.company;

            var settings = new JsonSerializerSettings();
            settings.TypeNameHandling = TypeNameHandling.Objects;
            return Ok(JsonConvert.SerializeObject(AchatAutomatiseService.Instance.RetournerListeOWHS_Wharehouses(EBSU).Where(y => Regex.IsMatch(y.WharehouseCode, "[A-Z]")).Select(x => new WhsDTO(x.WharehouseCode, x.WharehouseName)).ToList(), Formatting.Indented, settings));
        }
        [HttpGet]
        [Route("GetAllItems")]
        public ActionResult GetAllItems()
        {
            using CustomCompany connectionCompany = ConnectionFactory.Instance.GetLooseCompany();
            Company EBSU = connectionCompany.company;

            var settings = new JsonSerializerSettings();
            settings.TypeNameHandling = TypeNameHandling.Objects;
            return Ok(JsonConvert.SerializeObject(TransferAndroidService.Instance.GetAllItems(EBSU), Formatting.Indented, settings));
        }

        //   ****   Interactions with the table OIBQ (Bin Accumulator table || item, bin, qty)   ****   

        [HttpGet]
        [Route("IsBin/{binCode}")]
        public IActionResult IsBin(string binCode)
        {
            using CustomCompany connectionCompany = ConnectionFactory.Instance.GetLooseCompany();
            Company EBSU = connectionCompany.company;

            return Ok(TransferAndroidService.Instance.IsBin(EBSU, binCode));
        }
        [HttpGet]
        [Route("getAllBinCodes")]
        public IActionResult GetAllBinCodes()
        {
            using CustomCompany connectionCompany = ConnectionFactory.Instance.GetLooseCompany();
            Company EBSU = connectionCompany.company;

            var settings = new JsonSerializerSettings();
            settings.TypeNameHandling = TypeNameHandling.Objects;
            return Ok(JsonConvert.SerializeObject(TransferAndroidService.Instance.GetAllBinCodes(EBSU), Formatting.Indented, settings));
        }
        //get quantity by item for givin bin x or by bin for given item x
        [HttpGet]
        [Route("GetQtyByT/{binOrItemCode}")]
        public IActionResult GetQtyByT(string binOrItemCode)
        {
            using CustomCompany connectionCompany = ConnectionFactory.Instance.GetLooseCompany();
            Company EBSU = connectionCompany.company;

            var settings = new JsonSerializerSettings();
            settings.TypeNameHandling = TypeNameHandling.Objects;
            return Ok(JsonConvert.SerializeObject(TransferAndroidService.Instance.GetQuantityByGeneric(EBSU, binOrItemCode), Formatting.Indented, settings));
        }
        [HttpGet]
        [Route("GetItemsByBin/{binCode}")]
        public IActionResult GetQtyByBin(string binCode)
        {
            using CustomCompany connectionCompany = ConnectionFactory.Instance.GetLooseCompany();
            Company EBSU = connectionCompany.company;

            var settings = new JsonSerializerSettings();
            settings.TypeNameHandling = TypeNameHandling.Objects;
            return Ok(JsonConvert.SerializeObject(TransferAndroidService.Instance.GetItemsForBin(EBSU, binCode), Formatting.Indented, settings));
        }
        [HttpGet]
        [Route("GetBinsByItem/{itemCode}")]
        public IActionResult GetBinsByItem(string itemCode)
        {
            using CustomCompany connectionCompany = ConnectionFactory.Instance.GetLooseCompany();
            Company EBSU = connectionCompany.company;


            var settings = new JsonSerializerSettings();
            settings.TypeNameHandling = TypeNameHandling.Objects;
            return Ok(JsonConvert.SerializeObject(TransferAndroidService.Instance.GetBinsForItem(EBSU, itemCode), Formatting.Indented, settings));

        }

        //   ****   Get something by their code   ****   

        [HttpGet]
        [Route("GetBinByCode/{code}")]
        public IActionResult GetBinByCode(string code)
        {
            using CustomCompany connectionCompany = ConnectionFactory.Instance.GetLooseCompany();
            Company EBSU = connectionCompany.company;

            var settings = new JsonSerializerSettings();
            settings.TypeNameHandling = TypeNameHandling.Objects;
            return Ok(JsonConvert.SerializeObject(TransferAndroidService.Instance.GetBinDTO(EBSU, code), Formatting.Indented, settings));
        }
        [HttpGet]
        [Route("GetItemByCode/{code}")]
        public IActionResult GetItemByCode(string code)
        {
            using CustomCompany connectionCompany = ConnectionFactory.Instance.GetLooseCompany();
            Company EBSU = connectionCompany.company;

            var settings = new JsonSerializerSettings();
            settings.TypeNameHandling = TypeNameHandling.Objects;
            return Ok(JsonConvert.SerializeObject(TransferAndroidService.Instance.GetItemDTO(EBSU, code), Formatting.Indented, settings));
        }
        [HttpGet] // Suffix will be 'WIP' or '0'
        [Route("GetGenericBinOfWhs/{whsCode}/{suffix}")]
        public IActionResult GetGenericBinOfWhs(string whsCode)
        {
            using CustomCompany connectionCompany = ConnectionFactory.Instance.GetLooseCompany();
            Company EBSU = connectionCompany.company;

            var settings = new JsonSerializerSettings();
            settings.TypeNameHandling = TypeNameHandling.Objects;
            return Ok(JsonConvert.SerializeObject(TransferAndroidService.Instance.GetItemsForBin(EBSU, whsCode), Formatting.Indented, settings));
        }
        [HttpGet] // Suffix is optional. If none, it will get the Uoms for the Inventory at first
        [Route("GetUomsByItemCode/{itemCode}/{suffix?}")]
        public IActionResult GetUomsByItemCode(string itemCode, string suffix = "P")
        {

            return Ok(OuomService.Instance.GetAllUomForItemWithType(itemCode, suffix));
        }
        [HttpGet] //return 0 if item with given code does not exist in this specific bin
        [Route("GetQTYInBinForItem/{itemCode}/{binCode}")]
        public IActionResult GetQTYInBinForItem(string itemCode, string binCode)
        {
            using CustomCompany connectionCompany = ConnectionFactory.Instance.GetLooseCompany();
            Company EBSU = connectionCompany.company;

            var settings = new JsonSerializerSettings();
            settings.TypeNameHandling = TypeNameHandling.Objects;
            return Ok(JsonConvert.SerializeObject(TransferAndroidService.Instance.GetQTYinBinForItem(EBSU, itemCode, binCode), Formatting.Indented, settings));


        }

        [HttpGet]
        [Route("GetAllBins")]
        public IActionResult GetAllBins()
        {
            using CustomCompany connectionCompany = ConnectionFactory.Instance.GetLooseCompany();
            Company EBSU = connectionCompany.company;

            var settings = new JsonSerializerSettings();
            settings.TypeNameHandling = TypeNameHandling.Objects;
            return Ok(JsonConvert.SerializeObject(TransferAndroidService.Instance.GetAllBins(EBSU), Formatting.Indented, settings));
        }


        [HttpGet]
        [Route("GetDefaultBinOfWhs/{whscode}")]
        public IActionResult GetDefaultBinOfWhs(string whsCode)
        {
            using CustomCompany connectionCompany = ConnectionFactory.Instance.GetLooseCompany();
            Company EBSU = connectionCompany.company;

            var settings = new JsonSerializerSettings();
            settings.TypeNameHandling = TypeNameHandling.Objects;
            return Ok(JsonConvert.SerializeObject(TransferAndroidService.Instance.GetDefaultBinOfWhs(EBSU, whsCode), Formatting.Indented, settings));
        }
        [HttpGet]
        [Route("IsBinEmpty/{binCode}")]
        public IActionResult IsBinEmpty(string binCode)
        {
            using CustomCompany connectionCompany = ConnectionFactory.Instance.GetLooseCompany();
            Company EBSU = connectionCompany.company;

            var settings = new JsonSerializerSettings();
            settings.TypeNameHandling = TypeNameHandling.Objects;
            return Ok(JsonConvert.SerializeObject(TransferAndroidService.Instance.IsBinEmpty(EBSU, binCode), Formatting.Indented, settings));
        }

        [HttpGet]
        [Route("GetLastUserRef/{itemCode}/{binCode}")]
        public IActionResult GetLastUserRef(string itemCode, string binCode)
        {
            using CustomCompany connectionCompany = ConnectionFactory.Instance.GetLooseCompany();
            Company EBSU = connectionCompany.company;

            var settings = new JsonSerializerSettings();
            settings.TypeNameHandling = TypeNameHandling.Objects;
            return Ok(JsonConvert.SerializeObject(TransferAndroidService.Instance.GetLastUserRef(EBSU, itemCode, binCode), Formatting.Indented, settings));
        }

        //   ****   Interactions with the Purchase Orders   ****   

        [HttpGet]
        [Route("GetPurchaseOrders/{whsCode}/{lastNbDays}")]
        public IActionResult GetPurchaseOrders(string whsCode, int lastNbDays)
        {
            using CustomCompany connectionCompany = ConnectionFactory.Instance.GetLooseCompany();
            Company EBSU = connectionCompany.company;

            var settings = new JsonSerializerSettings();
            settings.TypeNameHandling = TypeNameHandling.Objects;
            return Ok(JsonConvert.SerializeObject(TransferAndroidService.Instance.GetPurchaseOrders(EBSU, lastNbDays, whsCode), Formatting.Indented, settings));
        }

        [HttpGet]
        [Route("GetFullPurchaseOrder/{docEntry}")]
        public IActionResult GetFullPurchaseOrder(int docEntry)
        {
            using CustomCompany connectionCompany = ConnectionFactory.Instance.GetLooseCompany();
            Company EBSU = connectionCompany.company;

            var settings = new JsonSerializerSettings();
            settings.TypeNameHandling = TypeNameHandling.Objects;
            return Ok(JsonConvert.SerializeObject(TransferAndroidService.Instance.GetFullPurchaseOrder(EBSU, docEntry), Formatting.Indented, settings));
        }

        [HttpGet]
        [Route("GetPoByNumAtCard/{search}")]
        public IActionResult GetPoByNumAtCard(string search)
        {
            using CustomCompany connectionCompany = ConnectionFactory.Instance.GetLooseCompany();
            Company EBSU = connectionCompany.company;

            var settings = new JsonSerializerSettings();
            settings.TypeNameHandling = TypeNameHandling.Objects;
            return Ok(JsonConvert.SerializeObject(TransferAndroidService.Instance.GetPoByNumAtCard(EBSU, search), Formatting.Indented, settings));
        }

        [HttpGet]
        [Route("" +
               "GetPoLastActionByItem" +
               "/{BaseAbsEnt}/{ItemCode}")]
        public IActionResult GetPoLastActionByItem(string BaseAbsEnt, string ItemCode)
        {
            using CustomCompany connectionCompany = ConnectionFactory.Instance.GetLooseCompany();
            Company EBSU = connectionCompany.company;

            return Ok(JsonConvert.SerializeObject(TransferAndroidService.Instance.GetPoLastActionByItem(EBSU, BaseAbsEnt, ItemCode), Formatting.Indented, new JsonSerializerSettings()));
        }
        [HttpPost]
        [Route("InsertScanEntry")]
        public IActionResult InsertScanEntry([FromBody] ScanEntry value)
        {
            MethodResponse<IActionResult> result = new MethodResponse<IActionResult>();
            try
            {
                using CustomCompany connectionCompany = ConnectionFactory.Instance.GetLooseCompany();
                Company EBSU = connectionCompany.company;
                TransferAndroidService.Instance.InsertScanEntry(value);
                result = new MethodResponse<IActionResult>(true, HttpWebResponseHelper.CreateGoodHttpResponse());
                return result.ResponseObject;
            }
            catch (Exception e)
            {
                result = new MethodResponse<IActionResult>(false, HttpWebResponseHelper.CreateBadHttpResponse(e));
                return result.ResponseObject;
            }
            finally
            {
                UserHelper.SaveUserAction(new UserHistory() { AppName = "MIC", Definition = $"insertscan {value.ItemCode}   Comment: {result.ResponseMessage}", Succeed = result.Succeed});

            }
        }
        [HttpGet]
        [Route("GetScanEntriesForBin/{binCode}")]
        public IActionResult GetScanEntriesForBin(string binCode)
        {
            List<ScanEntry> scans = TransferAndroidService.Instance.GetScanEntriesForBin(binCode);
            return Ok(WebHelper.Instance.SerializeObject(scans));
        }
        [HttpGet]
        [Route("GetScanEntriesForItem/{itemCode}")]
        public IActionResult GetScanEntriesForItem(string itemCode)
        {
            List<ScanEntry> scans = TransferAndroidService.Instance.GetScanEntriesForItem(itemCode);
            return Ok(WebHelper.Instance.SerializeObject(scans));
        }
    }
}
