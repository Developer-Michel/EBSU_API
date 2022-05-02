using EBSU_API.Helpers;
using EBSU_API.Services;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SAPbobsCOM;

namespace EBSU_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HistoryController : Controller
    {

        [HttpGet]
        [Route("GetHistoryWithFilter/{filters}")]
        public IActionResult GetBinsByItem(string filters)
        {
            using CustomCompany connectionCompany = ConnectionFactory.Instance.GetLooseCompany();
            Company EBSU = connectionCompany.company;


            var settings = new JsonSerializerSettings();
            settings.TypeNameHandling = TypeNameHandling.Objects;
            return Ok(JsonConvert.SerializeObject(HistoryService.GetHistoryWithFilter(filters)));
        }
    }
}
