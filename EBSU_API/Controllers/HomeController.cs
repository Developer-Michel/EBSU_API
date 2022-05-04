using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using EBSU_API.Helpers;
using EBSUStandardLibrary.MDL.StockTransferEntities;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;

namespace EBSU_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HomeController : Controller
    {
        private readonly IConfigurationRoot _appSettings;

        public HomeController(IConfigurationRoot appSettings)
        {
            _appSettings = appSettings;
        }

        [HttpGet]
        [Route("GetLatestVersion")]
        public IActionResult GetLatestVersion()
        {
            var settings = new JsonSerializerSettings();
            settings.TypeNameHandling = TypeNameHandling.Objects;
            return Ok(JsonConvert.SerializeObject(Assembly.GetExecutingAssembly().GetName().Version?.ToString(), Formatting.Indented, settings));
        }

        [HttpGet]
        [Route("GetCurrentSapDB")]
        public IActionResult GetCurrentSapDB()
        {
            var settings = new JsonSerializerSettings();
            settings.TypeNameHandling = TypeNameHandling.Objects;
            return Ok(JsonConvert.SerializeObject(_appSettings["SAPDatabase"], Formatting.Indented, settings));
        }
    }
}
