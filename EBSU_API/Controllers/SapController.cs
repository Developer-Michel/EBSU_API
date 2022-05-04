using EBSU_API.Services.SapDocServices;
using EBSU_API.Services.SapDocServices.SapDocLinesServices;
using EBSUStandardLibrary.Utilities.Helper;
using Microsoft.AspNetCore.Mvc;

namespace EBSU_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SapController : Controller
    {

        //[HttpGet]
        //[Route("GetUomsByItemCode/{itemCode}/{suffix?}")]
        //public IActionResult GetUomsByItemCode(string itemCode, string suffix = "P")
        //{


        //    return Ok(OuomService.Instance.GetAllUomForItemWithType(itemCode, suffix));
        //}

        //[HttpGet]
        //[Route("GetAllItemsDTO")]
        //public IActionResult GetAllItemsDTO()
        //{
           
        //    return Ok(WebHelper.Instance.SerializeObject(OitmService.Instance.GetAllItemsDTO()));
        //}
    }
}
