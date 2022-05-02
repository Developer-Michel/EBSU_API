using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Cors;
using System.Threading.Tasks;
using EBSU_API.Helpers;
using EBSU_API.Models;
using EBSU_API.Models.DataWareHouseModels;
using EBSU_API.Models.SapModels;
using EBSU_API.Services.SapDocServices;
using EBSU_API.Services.SapDocServices.SapDocLinesServices;
using EBSUStandardLibrary.MDL;
using EBSUStandardLibrary.MDL.DocModel;
using EBSUStandardLibrary.MDL.FloorFeedBack;
using EBSUStandardLibrary.Utilities;
using EBSUStandardLibrary.Utilities.Helper;
using Newtonsoft.Json.Linq;
using SAPbobsCOM;

namespace EBSU_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FloorFeedBackNestingController : Controller
    {
        [HttpPut]
        [Route("StartNesting")]
        public IActionResult StartNesting([FromBody] NestingDocumentDTO dto)
        {
            using CustomCompany connectionCompany = ConnectionFactory.Instance.GetLooseCompany();
            Company EBSU = connectionCompany.company;

            int docEntry = dto.DocEntry;
            int userId = dto.UserId;
            MethodResponse<string> result = FloorFeedBackService.Instance.ReleaseNesting(EBSU, docEntry, userId);
            if (result.Succeed)
            {
                return Ok(WebHelper.Instance.SerializeObject("SUCCES: " + result.ResponseObject));
            }
            return new ObjectResult(result.ResponseObject) { StatusCode = 512 };
        }
        [HttpPost]
        [Route("AddProductionQtyScie")]
        public IActionResult AddProductionQtyScie([FromBody] UniversalDto<AddProductionQtyDto> data)
        {
            var doc = data.Object;
            MethodResponse<IActionResult> result = new MethodResponse<IActionResult>();
            try
            {
                using CustomCompany connectionCompany = ConnectionFactory.Instance.GetLooseCompany();
                Company EBSU = connectionCompany.company;
                FloorFeedBackService.Instance.AddOporReleaseQtyForSaw(EBSU,doc);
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
        [HttpPost]
        [Route("CreateNesting")]
        public IActionResult CreateNesting([FromBody] UniversalDto<GenerateNestingDTO> data)
        {
            var doc = data.Object;
            MethodResponse<IActionResult> result = new MethodResponse<IActionResult>();
            try
            {
                using CustomCompany connectionCompany = ConnectionFactory.Instance.GetLooseCompany();
                Company EBSU = connectionCompany.company;
                FloorFeedBackService.Instance.CreateSawNesting(EBSU, doc);
                result = new MethodResponse<IActionResult>(true, HttpWebResponseHelper.CreateGoodHttpResponse());
                return result.ResponseObject;
            }
            catch (Exception e)
            {
                result = new MethodResponse<IActionResult>(false, HttpWebResponseHelper.CreateBadHttpResponse(e));
                return result.ResponseObject;
            }
            finally
            {
                UserHelper.SaveUserAction(new UserHistory() { AppName = "MIC", Definition = $"DocEntry Document type: {doc.NumAtCard}  Comment: {result.ResponseMessage}", Succeed = result.Succeed, UserId = doc.UserId });

            }
        }

        //after nesting workorder
        [HttpPost]
        [Route("GenerateWorkOrders")]
        public IActionResult GenerateWorkOrders([FromBody] UniversalDto<GenerateProductionOrdersDto> data)
        {

            var generateDto = data.Object;
            MethodResponse<IActionResult> result = new MethodResponse<IActionResult>();
            try
            {
                using CustomCompany connectionCompany = ConnectionFactory.Instance.GetLooseCompany();
                Company EBSU = connectionCompany.company;
                FloorFeedBackService.Instance.CreateWorkOrderAfterNestingCreation(EBSU, generateDto);
                result = new MethodResponse<IActionResult>(true, HttpWebResponseHelper.CreateGoodHttpResponse());
                return result.ResponseObject;
            }
            catch (Exception e)
            {
                result = new MethodResponse<IActionResult>(false, HttpWebResponseHelper.CreateBadHttpResponse(e));
                return result.ResponseObject;
            }
            finally
            {
                UserHelper.SaveUserAction(new UserHistory() { AppName = "MIC", Definition = $"DocEntry Document type {generateDto.Father}  Comment: {result.ResponseMessage}", Succeed = result.Succeed });

            }
        }
        //[HttpPost]
        //[Route("CompleteProductionScie")]
        //public IActionResult CompleteProductionScie([FromBody] JObject data)
        //{
        //    int docEntry = Convert.ToInt32(data["docEntry"]);
        //    string itemCode = data["itemCode"].ToString();
        //    int stageId = Convert.ToInt32(data["stageId"]);
        //    int userId = Convert.ToInt32(data["userId"]);
        //    string status = data["status"].ToString();
        //    //double qty = OworService.Instance.GetDoc(docEntry).PlannedQuantity;
        //    //KeyValuePair<bool, string> result1 = OworService.Instance.AddReleaseQty(docEntry, itemCode, stageId, qty, userId);
        //    KeyValuePair<bool, string> result = OworService.Instance.UpdateResourceStatusOfOwor(docEntry, itemCode, stageId, status, userId);
        //    if (result.Key)
        //    {
        //        return Ok(WebHelper.Instance.SerializeObject("SUCCES: " + result.Value));
        //    }
        //    return new ObjectResult(result.Value) { StatusCode = 512 };
        //}
    }
}
