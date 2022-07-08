using EBSU_API.Helpers;
using EBSU_API.Services.SapDocServices.Interface;
using EBSUStandardLibrary.MDL;
using EBSUStandardLibrary.MDL.SapModel.InventoryCounting;
using EBSUStandardLibrary.Models.DataWareHouseModels;
using EBSUStandardLibrary.Utilities;
using EBSUStandardLibrary.Utilities.Helper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EBSU_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InventoryCountingController : ControllerBase
    {
        private readonly IInventoryCountingService _inventoryCountingService;

        public InventoryCountingController(IInventoryCountingService inventoryCountingService)
        {
            _inventoryCountingService = inventoryCountingService;
        }

        [HttpPost]
        [Route("AddInventoryCountingLine")]
        public IActionResult AddInventoryCountingLine([FromBody] UniversalDto<InventoryCountingModel> data)
        {
            MethodResponse<IActionResult> result = new MethodResponse<IActionResult>();
            var doc = data.Object;
            try
            {
                _inventoryCountingService.AddInventoryCountingLine(doc);
                result = new MethodResponse<IActionResult>(true, HttpWebResponseHelper.CreateGoodHttpResponse());
                return result.ResponseObject;
            }
            catch (Exception e)
            {
                result = new MethodResponse<IActionResult>(false, HttpWebResponseHelper.CreateBadHttpResponse(e), responseMessage: e.Message);
                Logger.Log(e.Message + $" UserId: {data.User.Id} UserName: {data.User.UserName}");
                return result.ResponseObject;
            }
            finally
            {
                UserHelper.SaveUserAction(new UserHistory() { AppName = data.AppName, ActionName = data.MethodName, Definition = $"DocEntry:{doc.DocEntry} {result.ResponseMessage}", Succeed = result.Succeed, UserId = data.User.Id });

            }
        }
        [HttpPost]
        [Route("UpdateInventoryCountingLine")]
        public IActionResult UpdateInventoryCountingLine([FromBody] UniversalDto<InventoryCountingModel> data)
        {
            MethodResponse<IActionResult> result = new MethodResponse<IActionResult>();
            var doc = data.Object;
            try
            {
                _inventoryCountingService.UpdateInventoryCountingLine(doc);
                result = new MethodResponse<IActionResult>(true, HttpWebResponseHelper.CreateGoodHttpResponse());
                return result.ResponseObject;
            }
            catch (Exception e)
            {
                result = new MethodResponse<IActionResult>(false, HttpWebResponseHelper.CreateBadHttpResponse(e), responseMessage: e.Message);
                Logger.Log(e.Message + $" UserId: {data.User.Id} UserName: {data.User.UserName}");
                return result.ResponseObject;
            }
            finally
            {
                UserHelper.SaveUserAction(new UserHistory() { AppName = data.AppName, ActionName = data.MethodName, Definition = $"DocEntry:{doc.DocEntry} {result.ResponseMessage}", Succeed = result.Succeed, UserId = data.User.Id });

            }
        }
        [HttpPut]
        [Route("CloseDocumentForCounter")]
        public IActionResult CloseDocumentForCounter([FromBody] UniversalDto<InventoryCountingModel> data)
        {
            MethodResponse<IActionResult> result = new MethodResponse<IActionResult>();
            var doc = data.Object;
            try
            {
                _inventoryCountingService.CloseDocumentForCounter(doc);
                result = new MethodResponse<IActionResult>(true, HttpWebResponseHelper.CreateGoodHttpResponse());
                return result.ResponseObject;
            }
            catch (Exception e)
            {
                result = new MethodResponse<IActionResult>(false, HttpWebResponseHelper.CreateBadHttpResponse(e), responseMessage: e.Message);
                Logger.Log(e.Message + $" UserId: {data.User.Id} UserName: {data.User.UserName}");
                return result.ResponseObject;
            }
            finally
            {
                UserHelper.SaveUserAction(new UserHistory() { AppName = data.AppName, ActionName = data.MethodName, Definition = $"DocEntry:{doc.DocEntry} {result.ResponseMessage}", Succeed = result.Succeed, UserId = data.User.Id });

            }
        }
        [HttpPut]
        [Route("UpdateInventoryCounterOfDoc")]
        public IActionResult UpdateInventoryCounterOfDoc([FromBody] UniversalDto<InventoryCountingModel> data)
        {
            MethodResponse<IActionResult> result = new MethodResponse<IActionResult>();
            var doc = data.Object;
            try
            {
                _inventoryCountingService.UpdateCounterOfDoc(doc);
                result = new MethodResponse<IActionResult>(true, HttpWebResponseHelper.CreateGoodHttpResponse());
                return result.ResponseObject;
            }
            catch (Exception e)
            {
                result = new MethodResponse<IActionResult>(false, HttpWebResponseHelper.CreateBadHttpResponse(e), responseMessage: e.Message);
                Logger.Log(e.Message + $" UserId: {data.User.Id} UserName: {data.User.UserName}");
                return result.ResponseObject;
            }
            finally
            {
                UserHelper.SaveUserAction(new UserHistory() { AppName = data.AppName, ActionName = data.MethodName, Definition = $"DocEntry:{doc.DocEntry} {result.ResponseMessage}", Succeed = result.Succeed, UserId = data.User.Id });

            }
        }
        [HttpPost]
        [Route("CreateDocument")]
        public IActionResult CreateDocument([FromBody] UniversalDto<InventoryCountingModel> data)
        {
            MethodResponse<IActionResult> result = new MethodResponse<IActionResult>();
            var doc = data.Object;
            try
            {
                
                result = new MethodResponse<IActionResult>(true, HttpWebResponseHelper.CreateGoodHttpResponse(_inventoryCountingService.CreateDocument(doc)));
                return result.ResponseObject;
            }
            catch (Exception e)
            {
                result = new MethodResponse<IActionResult>(false, HttpWebResponseHelper.CreateBadHttpResponse(e), responseMessage: e.Message);
                Logger.Log(e.Message + $" UserId: {data.User.Id} UserName: {data.User.UserName}");
                return result.ResponseObject;
            }
            finally
            {
                UserHelper.SaveUserAction(new UserHistory() { AppName = data.AppName, ActionName = data.MethodName, Definition = $"DocEntry:{doc.DocEntry} {result.ResponseMessage}", Succeed = result.Succeed, UserId = data.User.Id });

            }
        }
    }
}
