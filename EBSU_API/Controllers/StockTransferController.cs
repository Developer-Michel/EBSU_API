using EBSU_API.Helpers;
using EBSU_API.Services.SapDocServices.Interface;
using EBSUStandardLibrary.MDL;
using EBSUStandardLibrary.MDL.SapModel.StockTransfers;
using EBSUStandardLibrary.Models.DataWareHouseModels;
using EBSUStandardLibrary.Utilities;
using EBSUStandardLibrary.Utilities.Converter;
using EBSUStandardLibrary.Utilities.Helper;
using Microsoft.AspNetCore.Mvc;
using SAPbobsCOM;

namespace EBSU_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StockTransferController : Controller
    {
        private readonly IStockTransferService _stockTransferService;
        private readonly IStockTransferLineService _stockTransferLineService;
        private Company EBSU;
        public StockTransferController(IStockTransferService stockTransferService, IStockTransferLineService stockTransferLineService, ConnectionFactory connectionFactory)
        {
            _stockTransferService = stockTransferService;
            _stockTransferLineService = stockTransferLineService;
            CustomCompany connectionCompany = connectionFactory.GetLooseCompany();
            EBSU = connectionCompany.company;
        }

        [HttpPost]
        [Route("CreateDoc")]
        public IActionResult CreateDoc([FromBody] UniversalDto<StockTransferModel> data)
        {
            MethodResponse<IActionResult> result = new MethodResponse<IActionResult>();
            var doc = data.Object;
            int docEntry = -1;
            try
            {

                var sapDoc = _stockTransferService.CreateDoc(EBSU, doc);
                _stockTransferLineService.AddLinesToDocument(sapDoc, doc.Lines);
                docEntry = _stockTransferService.Add(EBSU, sapDoc);
                result = new MethodResponse<IActionResult>(true, HttpWebResponseHelper.CreateGoodHttpResponse(docEntry));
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
                UserHelper.SaveUserAction(new UserHistory() { AppName = data.AppName, ActionName = data.MethodName, Definition = $"DocEntry:{docEntry} {result.ResponseMessage}", Succeed = result.Succeed, UserId = data.User.UserCode });

            }
        }
        [HttpPost]
        [Route("AddLinesToDoc")]
        public IActionResult AddLinesToDoc([FromBody] UniversalDto<StockTransferModel> data)
        {
            MethodResponse<IActionResult> result = new MethodResponse<IActionResult>();
            var doc = data.Object;
            try
            {
    
                var sapDoc = _stockTransferService.GetDoc(EBSU, SAPBoObjectConverter.ToBoObjectTypes(doc.ObjectType), doc.DocEntry);
                _stockTransferLineService.AddLinesToDocument(sapDoc, doc.Lines);
                _stockTransferService.Update(EBSU, sapDoc);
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
        [HttpDelete]
        [Route("RemoveLinesOfDoc")]
        public IActionResult RemoveLinesOfDoc([FromBody] UniversalDto<StockTransferModel> data)
        {
            MethodResponse<IActionResult> result = new MethodResponse<IActionResult>();
            var doc = data.Object;
            try
            {
           
                StockTransfer sapDoc = _stockTransferService.GetDoc(EBSU, SAPBoObjectConverter.ToBoObjectTypes(doc.ObjectType), doc.DocEntry);
                _stockTransferLineService.RemoveLinesOfDocument(sapDoc, doc.Lines);
                _stockTransferService.Update(EBSU, sapDoc);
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
        [HttpPut]
        [Route("UpdateDocLine")]
        public IActionResult UpdateDocLine([FromBody] UniversalDto<StockTransferModel> data)
        {
            MethodResponse<IActionResult> result = new MethodResponse<IActionResult>();
            var doc = data.Object;
            try
            {
            
                var sapDoc = _stockTransferService.GetDoc(EBSU, SAPBoObjectConverter.ToBoObjectTypes(doc.ObjectType), doc.DocEntry);


                _stockTransferLineService.UpdateLines(sapDoc, doc.Lines);


                _stockTransferService.Update(EBSU, sapDoc);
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
        [HttpPut]
        [Route("ChangeDocStatus")]
        public IActionResult UpdateDocStatus([FromBody] UniversalDto<StockTransferModel> data)
        {
            MethodResponse<IActionResult> result = new MethodResponse<IActionResult>();
            var doc = data.Object;
            try
            {
                var sapDoc = _stockTransferService.GetDoc(EBSU, SAPBoObjectConverter.ToBoObjectTypes(doc.ObjectType), doc.DocEntry);
                _stockTransferService.ChangeDocStatus(sapDoc, doc.Status);

                _stockTransferService.Update(EBSU, sapDoc);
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
        [HttpPut]
        [Route("PendingApproval")]
        public IActionResult PendingApproval([FromBody] UniversalDto<StockTransferModel> data)
        {
            MethodResponse<IActionResult> result = new MethodResponse<IActionResult>();
            var doc = data.Object;
            try
            {
                var sapDoc = _stockTransferService.GetDoc(EBSU, SAPBoObjectConverter.ToBoObjectTypes(doc.ObjectType), doc.DocEntry);
                _stockTransferService.PendingApproval(sapDoc);
                _stockTransferService.Update(EBSU, sapDoc);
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
    }
}
