//using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Http;
using ActionResult = System.Web.Mvc.ActionResult;
using RouteAttribute = System.Web.Mvc.RouteAttribute;
using HttpPostAttribute = System.Web.Mvc.HttpPostAttribute;
using EBSU_PRINT_API.Services;
using FromBodyAttribute = Microsoft.AspNetCore.Mvc.FromBodyAttribute;

namespace EBSU_PRINT_API.Controllers
{
    //[Route("api/[controller]")]
    //[ApiController]
    public class PrintController : Controller
    {
        //[HttpPost]
        //[Route("/PrintLabel")]
        public ActionResult PrintLabel([FromBody] string FileName, [FromBody] string PrinterName)
        {
            BTWPrintService.Print(FileName, PrinterName);

            return Json("Ok");
        }
    }
}