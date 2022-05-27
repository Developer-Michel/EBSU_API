//using EBSU_API.Helpers;
//using EBSU_API.Services;
//using EBSU_API.Services.Interface;
//using Microsoft.AspNetCore.Mvc;
//using Newtonsoft.Json;
//using SAPbobsCOM;

//namespace EBSU_API.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class HistoryController : ControllerBase
//    {
//        private readonly IHistoryService _historyService;

//        public HistoryController(IHistoryService historyService)
//        {
//            _historyService = historyService;
//        }

//        [HttpGet]
//        [Route("GetHistoryWithFilter/{filters}")]
//        public IActionResult GetBinsByItem(string filters)
//        {
//            var settings = new JsonSerializerSettings();
//            settings.TypeNameHandling = TypeNameHandling.Objects;
//            return Ok(JsonConvert.SerializeObject(_historyService.GetHistoryWithFilter(filters)));
//        }
//    }
//}
