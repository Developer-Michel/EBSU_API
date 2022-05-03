using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Threading.Tasks;
using EBSU_API.DAO;
using EBSU_API.Helpers;
using EBSU_API.Models.DataWareHouseModels;
using EBSU_API.Services;
using EBSU_API.Services.Interface;
using EBSU_API.Services.SapDocServices;
using EBSU_API.Services.SapDocServices.Interface;
using EBSU_API.Services.SapDocServices.SapDocLinesServices;
using EBSUStandardLibrary.MDL;
using EBSUStandardLibrary.MDL.SapModel;
using EBSUStandardLibrary.Utilities.Helper;
using EBSUStandardLibrary.MDL.FloorFeedBack;
using EBSUStandardLibrary.Models.DataWareHouseModels;
using EBSUStandardLibrary.Utilities;
using iText.Html2pdf.Html;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using SAPbobsCOM;

namespace EBSU_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FloorFeedBackController : Controller
    {
        private readonly IFloorFeedBackService _floorFeedBackService;
        private readonly IDocumentService _documentService;

        public FloorFeedBackController(IFloorFeedBackService floorFeedBackService, IDocumentService documentService)
        {
            _floorFeedBackService = floorFeedBackService;
            _documentService = documentService;
        }

        [HttpPost]
        [Route("GetMrpData")]
        public  IActionResult GetMrpData([FromBody] MRPDataSpecificationDTO dto)
        {
            List<DocByQty> result = _floorFeedBackService.GetMrpData(dto.From,dto.To,dto.WhsCodes);

            return Ok(WebHelper.Instance.SerializeObject(result));
        }


        [HttpGet]
        [Route("GetValidItem")]
        public IActionResult GetValidItem()
        {
           return Ok(JsonConvert.SerializeObject(InMemoryDao.Instance.OitmList));

        }
    }
}
