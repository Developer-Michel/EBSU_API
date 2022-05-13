using EBSU_API.Helpers;
using EBSU_API.Services.Interface;
using EBSUStandardLibrary.MDL;
using EBSUStandardLibrary.MDL.FloorFeedBack;
using EBSUStandardLibrary.Models.DataWareHouseModels;
using EBSUStandardLibrary.Utilities;
using EBSUStandardLibrary.Utilities.Helper;
using Microsoft.AspNetCore.Mvc;
using SAPbobsCOM;

namespace EBSU_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FloorFeedBackNestingController : ControllerBase,IDisposable
    {
        private readonly IFloorFeedBackService _floorFeedBackService;
        private readonly Company EBSU;
        private readonly ConnectionFactory _connectionFactory;
        private readonly CustomCompany connectionCompany;
        public FloorFeedBackNestingController(IFloorFeedBackService floorFeedBackService, ConnectionFactory connectionFactory)
        {
            _floorFeedBackService = floorFeedBackService;
            _connectionFactory = connectionFactory;
            connectionCompany = connectionFactory.GetLooseCompany();
            EBSU = connectionCompany.company;
        }

        [HttpPut]
        [Route("StartNesting")]
        public IActionResult StartNesting([FromBody] UniversalDto<NestingDocumentDTO> data)
        {
        
            MethodResponse<IActionResult> result = new MethodResponse<IActionResult>();
            var doc = data.Object;
            try
            {
                _floorFeedBackService.ReleaseNesting(EBSU, doc.DocEntry);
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
        [Route("AddProductionQtyScie")]
        public IActionResult AddProductionQtyScie([FromBody] UniversalDto<AddProductionQtyDto> data)
        {
            var doc = data.Object;
            MethodResponse<IActionResult> result = new MethodResponse<IActionResult>();
            try
            {
        
                _floorFeedBackService.AddOporReleaseQtyForSaw(EBSU,doc);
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

                _floorFeedBackService.CreateSawNesting(EBSU, doc);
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

                _floorFeedBackService.CreateWorkOrderAfterNestingCreation(EBSU, generateDto);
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
        [HttpPost]
        [Route("CompleteNesting")]
        public IActionResult CompleteNesting(UniversalDto<int> data)
        {
            MethodResponse<IActionResult> result = new MethodResponse<IActionResult>();
            int docEntry = data.Object;
            try
            {
    
                //double qty = OworService.Instance.GetDoc(docEntry).PlannedQuantity;
                //KeyValuePair<bool, string> result1 = OworService.Instance.AddReleaseQty(docEntry, itemCode, stageId, qty, userId);
                _floorFeedBackService.CompleteNesting(EBSU, docEntry);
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
                UserHelper.SaveUserAction(new UserHistory() { AppName = "MIC", Definition = $"DocEntry {docEntry}  Comment: {result.ResponseMessage}", Succeed = result.Succeed });

            }
        }

        public void Dispose()
        {
            connectionCompany.Dispose();
        }
    }
}
