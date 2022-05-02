using System.Web.Helpers;
using EBSU_API.Services;
using EBSUStandardLibrary.MDL.DataStructure;
using EBSUStandardLibrary.Utilities.Helper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace EBSU_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BarcodeController : ControllerBase
    {
        [HttpGet]
        [Route("IsBarcodeValid/{barcode}")]
        public IActionResult IsBarcodeValid(string barcode)
        {
            return Ok(WebHelper.Instance.SerializeObject(BarcodeService.Instance.IsBarcodeNotAlreadyUsed(barcode)));
        }

        [HttpPost]
        [Route("PostBarcode")]
        public IActionResult PostBarcode([FromBody] BarcodeDTO body)
        {
            BarcodeService.Instance.PostBarcode(body.Barcode);
            return Ok(WebHelper.Instance.SerializeObject(true));
        }
    }
}
