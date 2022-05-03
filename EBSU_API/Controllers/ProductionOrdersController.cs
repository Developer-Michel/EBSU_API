using System;
using System.Collections.Generic;
using System.Linq;
using EBSU_API.Helpers;
using EBSU_API.Services.SapDocServices;
using EBSU_API.Services.SapDocServices.Interface;
using EBSU_API.Services.SapDocServices.SapDocLinesServices;
using EBSUStandardLibrary.MDL;
using EBSUStandardLibrary.MDL.SapModel;
using EBSUStandardLibrary.MDL.FloorFeedBack;
using EBSUStandardLibrary.Models.DataWareHouseModels;
using EBSUStandardLibrary.Utilities;
using EBSUStandardLibrary.Utilities.Helper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using SAPbobsCOM;

namespace EBSU_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductionOrdersController : ControllerBase
    {
        private readonly IProductionOrdersService _productionOrdersService;

        public ProductionOrdersController(IProductionOrdersService productionOrdersService)
        {
            _productionOrdersService = productionOrdersService;
        }

        [HttpPost]
        [Route("GenerateWorkOrdersFromOrdr")]
        public IActionResult GenerateWorkOrders([FromBody] UniversalDto<int> data)
        {
            using CustomCompany connectionCompany = ConnectionFactory.Instance.GetLooseCompany();
            Company EBSU = connectionCompany.company;

            int docEntry = data.Object;

            //DateTime newDate = Convert.ToDateTime(data["date"]);
            MethodResponse<IActionResult> result = new MethodResponse<IActionResult>();
            try
            {
                _productionOrdersService.GenerateWorkOrdersFromOrdr(EBSU, docEntry);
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
                UserHelper.SaveUserAction(new UserHistory() { AppName = data.AppName, ActionName = data.MethodName, Definition = $"DocEntry:{docEntry} {result.ResponseMessage}", Succeed = result.Succeed, UserId = data.User.UserCode });

            }
        }
        [HttpGet]
        [Route("GetExpectedNewRoutingProductionOrder/{docEntry}/{date}/{typeofRouting}")]
        public IActionResult GetExpectedNewRoutingProductionOrder(int docEntry, DateTime date, char typeOfRouting = 'S')
        {
            using CustomCompany connectionCompany = ConnectionFactory.Instance.GetLooseCompany();
            Company EBSU = connectionCompany.company;
            return Ok(WebHelper.Instance.SerializeObject(_productionOrdersService.GetExpectedNewRoutingProductionOrder(EBSU, docEntry, date, typeOfRouting)));
        }

        [HttpPut]
        [Route("UpdateResourceStatusOfOWOR")]
        public IActionResult UpdateResourceStatusOfOwor([FromBody] UniversalDto<ProductionOrdersLineModel> data)
        {
            using CustomCompany connectionCompany = ConnectionFactory.Instance.GetLooseCompany();
            Company EBSU = connectionCompany.company;

            ProductionOrdersLineModel doc = data.Object;

            MethodResponse<IActionResult> result = new MethodResponse<IActionResult>();

            try
            {
                _productionOrdersService.UpdateResourceStatus(EBSU, doc);
                result = new MethodResponse<IActionResult>(true, HttpWebResponseHelper.CreateGoodHttpResponse());
                return result.ResponseObject;
            }
            catch (Exception e)
            {
                result = new MethodResponse<IActionResult>(false, HttpWebResponseHelper.CreateBadHttpResponse(e));
                Logger.Log(e.Message+$" UserId: {data.User.UserCode} UserName: {data.User.UserName}");
                return result.ResponseObject;
            }
            finally
            {
                UserHelper.SaveUserAction(new UserHistory() { AppName = data.AppName, ActionName = data.MethodName, Definition = $"DocEntry:{doc.DocEntry} {result.ResponseMessage}", Succeed = result.Succeed, UserId = data.User.UserCode });

            }
        }

        [HttpPost]
        [Route("AddProductionQty")]
        public IActionResult AddProductionQty([FromBody] UniversalDto<AddProductionQtyDto> data)
        {
            MethodResponse<IActionResult> result = new MethodResponse<IActionResult>();
            var doc = data.Object;
            try
            {
                using CustomCompany connectionCompany = ConnectionFactory.Instance.GetLooseCompany();
                Company EBSU = connectionCompany.company;
                _productionOrdersService.AddReleaseQty(EBSU, doc);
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
        [Route("UpdateResourceDate")]
        public IActionResult UpdateResourceDate([FromBody] UniversalDto<ProductionOrdersLineModel> data)
        {
            var doc = data.Object;
            MethodResponse<IActionResult> result = new MethodResponse<IActionResult>();
            try
            {
                using CustomCompany connectionCompany = ConnectionFactory.Instance.GetLooseCompany();
                Company EBSU = connectionCompany.company;
                _productionOrdersService.UpdateResourceDate(EBSU, doc);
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
        //[HttpGet]
        //[Route("GetProductionOrderLineByDocEntry/{docEntry}")]
        //public IActionResult GetProductionOrderLineByDocEntry(int docEntry)
        //{
        //    MethodResponse<IActionResult> result = new MethodResponse<IActionResult>();
        //    try
        //    {
        //        using CustomCompany connectionCompany = ConnectionFactory.Instance.GetLooseCompany();
        //        Company EBSU = connectionCompany.company;
        //        result = new MethodResponse<IActionResult>(true, HttpWebResponseHelper.CreateGoodHttpResponse(
        //            WebHelper.Instance.SerializeObject(Wor1Service.Instance.GetProductionOrderLineByDocEntry(EBSU, docEntry)
        //            )));
        //        return result.ResponseObject;
        //    }
        //    catch (Exception e)
        //    {
        //        result = new MethodResponse<IActionResult>(false, HttpWebResponseHelper.CreateBadHttpResponse(e));
        //        Logger.Log(e.Message);
        //        return result.ResponseObject;
        //    }


        //}
        [HttpPut]
        [Route("StartProductionOrder")]
        public IActionResult StartProductionOrder([FromBody] UniversalDto<int> data)
        {
            MethodResponse<IActionResult> result = new MethodResponse<IActionResult>();
            var docEntry = data.Object;
            try
            {
                using CustomCompany connectionCompany = ConnectionFactory.Instance.GetLooseCompany();
                Company EBSU = connectionCompany.company;
                ProductionOrders po = _productionOrdersService.GetDoc(EBSU, docEntry);
                _productionOrdersService.UpdateStatusOwor(po, "R");
                _productionOrdersService.Update(EBSU, po);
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
                UserHelper.SaveUserAction(new UserHistory() { AppName = data.AppName, ActionName = data.MethodName, Definition = $"DocEntry:{docEntry} {result.ResponseMessage}", Succeed = result.Succeed, UserId = data.User.UserCode });

            }
        }
        [HttpPut]
        [Route("UpdateProductionOrderDate")]
        public IActionResult UpdateProductionOrderDate([FromBody] UniversalDto<UpdateOworDto> data)
        {
            var updateDoc = data.Object;
            MethodResponse<IActionResult> result = new MethodResponse<IActionResult>();
            try
            {
                using CustomCompany connectionCompany = ConnectionFactory.Instance.GetLooseCompany();
                Company EBSU = connectionCompany.company;

                _productionOrdersService.UpdateDate(EBSU, updateDoc);
                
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

                UserHelper.SaveUserAction(new UserHistory() { AppName = data.AppName, ActionName = data.MethodName, Definition = $"DocEntries:{updateDoc.DocEntry} {result.ResponseMessage}", Succeed = result.Succeed, UserId = data.User.UserCode });

            }
        }
        [HttpPut]
        [Route("ChangeDocumentRooting")]
        public IActionResult ChangeDocumentRooting([FromBody] UniversalDto<UpdateOworDto> data)
        {
            MethodResponse<IActionResult> result = new MethodResponse<IActionResult>();
            var updateDoc = data.Object;
            try
            {
                using CustomCompany connectionCompany = ConnectionFactory.Instance.GetLooseCompany();
                Company EBSU = connectionCompany.company;


                _productionOrdersService.ChangeRoutingDocumentProductionOrder(EBSU, updateDoc);
                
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
                UserHelper.SaveUserAction(new UserHistory() { AppName = data.AppName, ActionName = data.MethodName, Definition = $"DocEntry:{updateDoc.DocEntry} {result.ResponseMessage}", Succeed = result.Succeed, UserId = data.User.UserCode });

            }
        }

    }
}
