using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace EBSU_PRINT_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PrintController : Controller
    {
        // GET: Print
        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [Route("/PrintLabel")]
        public IActionResult PrintLabel()
        {
            return Ok();
        }
    }
}