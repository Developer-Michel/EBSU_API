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
using EBSU_API.Services.SapDocServices;
using EBSU_API.Services.SapDocServices.SapDocLinesServices;
using EBSUStandardLibrary.MDL;
using EBSUStandardLibrary.MDL.DocModel;
using EBSUStandardLibrary.Utilities.Helper;
using EBSUStandardLibrary.MDL.FloorFeedBack;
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
        [HttpPost]
        [Route("GetMrpData")]
        public  IActionResult GetMrpData([FromBody] MRPDataSpecificationDTO dto)
        {
            List<DocByQty> result = FloorFeedBackService.Instance.GetMrpData(dto.From,dto.To,dto.WhsCodes);

            return Ok(WebHelper.Instance.SerializeObject(result));
        }

        [HttpPut]
        [Route("UpdateQtyLineOPRQ")]
        public IActionResult UpdateQtyLine([FromBody] UniversalDto<DocumentModel> data)
        {
            var doc = data.Object;
            MethodResponse<IActionResult> result = new MethodResponse<IActionResult>();
            try
            {
                using CustomCompany connectionCompany = ConnectionFactory.Instance.GetLooseCompany();
                Company EBSU = connectionCompany.company;
                var po = DocumentService.Instance.GetDoc(EBSU, BoObjectTypes.oPurchaseRequest, doc.DocEntry);
                doc.Lines.ForEach(line=> DocLineService.Instance.UpdateLine(po, line));
                DocumentService.Instance.Update(EBSU, po);
                result = new MethodResponse<IActionResult>(true, HttpWebResponseHelper.CreateGoodHttpResponse());
                return result.ResponseObject;
            }
            catch (Exception e)
            {
                result = new MethodResponse<IActionResult>(false, HttpWebResponseHelper.CreateBadHttpResponse(e));
                Logger.Log(e.Message + $" UserId: {data.User.UserCode} UserName: {data.User.UserName}");
                return result.ResponseObject;
            }
            finally
            {
                UserHelper.SaveUserAction(new UserHistory() { AppName = data.AppName, ActionName = data.MethodName, Definition = $"DocEntry:{doc.DocEntry} {result.ResponseMessage}", Succeed = result.Succeed, UserId = data.User.UserCode });

            }



        }

        [HttpGet]
        [Route("GetValidItem")]
        public IActionResult GetValidItem()
        {
           return Ok(JsonConvert.SerializeObject(InMemoryDao.Instance.OitmList));

        }
    }
}
