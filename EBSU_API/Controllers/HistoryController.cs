using EBSU_API.Helpers;
using EBSU_API.Services;
using EBSU_API.Services.Interface;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SAPbobsCOM;

namespace EBSU_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HistoryController : Controller
    {
        private readonly IHistoryService _historyService;
        private readonly ConnectionFactory _connectionFactory;

        public HistoryController(IHistoryService historyService, ConnectionFactory connectionFactory)
        {
            _historyService = historyService;
            _connectionFactory = connectionFactory;
            CustomCompany connectionCompany = connectionFactory.GetLooseCompany();
        }

        [HttpGet]
        [Route("GetHistoryWithFilter/{filters}")]
        public IActionResult GetBinsByItem(string filters)
        {
            var settings = new JsonSerializerSettings();
            settings.TypeNameHandling = TypeNameHandling.Objects;
            return Ok(JsonConvert.SerializeObject(_historyService.GetHistoryWithFilter(filters)));
        }
    }
}
