
//using EBSU_API.Services;
//using EBSUStandardLibrary.MDL.DataStructure;
//using EBSUStandardLibrary.Services;
//using EBSUStandardLibrary.Services.Interface;
//using EBSUStandardLibrary.Utilities.Helper;
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;
//using Newtonsoft.Json;

//namespace EBSU_API.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class BarcodeController : ControllerBase
//    {
//        private readonly IBarcodeService _barcodeService;
//        public BarcodeController(IBarcodeService barcodeService)
//        {
//            _barcodeService = barcodeService;
//        }
//        [HttpGet]
//        [Route("IsBarcodeValid/{barcode}")]
//        public IActionResult IsBarcodeValid(string barcode)
//        {
//            return Ok(WebHelper.Instance.SerializeObject(_barcodeService.IsBarcodeNotAlreadyUsed(barcode)));
//        }

//        [HttpPost]
//        [Route("PostBarcode")]
//        public IActionResult PostBarcode([FromBody] BarcodeDTO body)
//        {
//            _barcodeService.PostBarcode(body.Barcode);
//            return Ok(WebHelper.Instance.SerializeObject(true));
//        }
//    }
//}
