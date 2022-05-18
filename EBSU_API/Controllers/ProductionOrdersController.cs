using System;
using System.Collections.Generic;
using System.Linq;
using EBSU_API.Helpers;
using EBSU_API.Services.Interface;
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
        private readonly INestingService _floorFeedBackService;

        public ProductionOrdersController(IProductionOrdersService productionOrdersService, INestingService floorFeedBackService)
        {
            _productionOrdersService = productionOrdersService;
            _floorFeedBackService = floorFeedBackService;
        }

        [HttpPost]
        [Route("GenerateWorkOrdersFromOrdr")]
        public IActionResult GenerateWorkOrdersFromOrdr([FromBody] UniversalDto<DocumentModel> data)
        {


            int docEntry = data.Object.DocEntry;

            //DateTime newDate = Convert.ToDateTime(data["date"]);
            MethodResponse<IActionResult> result = new MethodResponse<IActionResult>();
            try
            {
                _productionOrdersService.GenerateWorkOrdersFromOrdr(docEntry);
                result = new MethodResponse<IActionResult>(true, HttpWebResponseHelper.CreateGoodHttpResponse());
                return result.ResponseObject;
            }
            catch (Exception e)
            {
                result = new MethodResponse<IActionResult>(false, HttpWebResponseHelper.CreateBadHttpResponse(e), e.Message);
                Logger.Log(e.Message + $" UserId: {data.User.Id} UserName: {data.User.UserName}");
                return result.ResponseObject;
            }
            finally
            {
                UserHelper.SaveUserAction(new UserHistory() { AppName = data.AppName, ActionName = data.MethodName, Definition = $"DocEntry:{docEntry} {result.ResponseMessage}", Succeed = result.Succeed, UserId = data.User.Id });

            }
        }
        [HttpGet]
        [Route("GetExpectedNewRoutingProductionOrder/{docEntry}/{date}/{typeofRouting}")]
        public IActionResult GetExpectedNewRoutingProductionOrder(int docEntry, DateTime date, char typeOfRouting = 'S')
        {
            return Ok(WebHelper.Instance.SerializeObject(_productionOrdersService.GetExpectedNewRoutingProductionOrder( docEntry, date, typeOfRouting)));
        }

        [HttpPut]
        [Route("UpdateResourceStatus")]
        public IActionResult UpdateResourceStatus([FromBody] UniversalDto<ProductionOrdersLineModel> data)
        {
           

            ProductionOrdersLineModel doc = data.Object;

            MethodResponse<IActionResult> result = new MethodResponse<IActionResult>();

            try
            {
                _productionOrdersService.UpdateResourceStatus(doc);
                result = new MethodResponse<IActionResult>(true, HttpWebResponseHelper.CreateGoodHttpResponse());
                return result.ResponseObject;
            }
            catch (Exception e)
            {
                result = new MethodResponse<IActionResult>(false, HttpWebResponseHelper.CreateBadHttpResponse(e), e.Message);
                Logger.Log(e.Message+$" UserId: {data.User.Id} UserName: {data.User.UserName}");
                return result.ResponseObject;
            }
            finally
            {
                UserHelper.SaveUserAction(new UserHistory() { AppName = data.AppName, ActionName = data.MethodName, Definition = $"DocEntry:{doc.DocEntry} {result.ResponseMessage}", Succeed = result.Succeed, UserId = data.User.Id });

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
            
                _productionOrdersService.AddReleaseQty( doc);
                result = new MethodResponse<IActionResult>(true, HttpWebResponseHelper.CreateGoodHttpResponse());
                return result.ResponseObject;
            }
            catch (Exception e)
            {
                result = new MethodResponse<IActionResult>(false, HttpWebResponseHelper.CreateBadHttpResponse(e), e.Message);
                Logger.Log(e.Message + $" UserId: {data.User.Id} UserName: {data.User.UserName}");
                return result.ResponseObject;
            }
            finally
            {
                UserHelper.SaveUserAction(new UserHistory() { AppName = data.AppName, ActionName = data.MethodName, Definition = $"DocEntry:{doc.DocEntry} {result.ResponseMessage}", Succeed = result.Succeed, UserId = data.User.Id });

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
           
                _productionOrdersService.UpdateResourceDate(doc);
                result = new MethodResponse<IActionResult>(true, HttpWebResponseHelper.CreateGoodHttpResponse());
                return result.ResponseObject;
            }
            catch (Exception e)
            {
                result = new MethodResponse<IActionResult>(false, HttpWebResponseHelper.CreateBadHttpResponse(e), e.Message);
                Logger.Log(e.Message + $" UserId: {data.User.Id} UserName: {data.User.UserName}");
                return result.ResponseObject;
            }
            finally
            {
                UserHelper.SaveUserAction(new UserHistory() { AppName = data.AppName, ActionName = data.MethodName, Definition = $"DocEntry:{doc.DocEntry} {result.ResponseMessage}", Succeed = result.Succeed, UserId = data.User.Id });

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
        public IActionResult StartProductionOrder([FromBody] UniversalDto<ProductionOrdersModel> data)
        {
            MethodResponse<IActionResult> result = new MethodResponse<IActionResult>();
            var docEntry = data.Object.DocEntry;
            try
            {
                ProductionOrders po = _productionOrdersService.GetDoc( docEntry);
                _productionOrdersService.UpdateStatusOwor(po, "R");
                _productionOrdersService.Update( po);
                result = new MethodResponse<IActionResult>(true, HttpWebResponseHelper.CreateGoodHttpResponse());
                return result.ResponseObject;
            }
            catch (Exception e)
            {
                result = new MethodResponse<IActionResult>(false, HttpWebResponseHelper.CreateBadHttpResponse(e), e.Message);
                Logger.Log(e.Message + $" UserId: {data.User.Id} UserName: {data.User.UserName}");
                return result.ResponseObject;
            }
            finally
            {
                UserHelper.SaveUserAction(new UserHistory() { AppName = data.AppName, ActionName = data.MethodName, Definition = $"DocEntry:{docEntry} {result.ResponseMessage}", Succeed = result.Succeed, UserId = data.User.Id });

            }
        }
        [HttpPut]
        [Route("UpdateDate")]
        public IActionResult UpdateDate([FromBody] UniversalDto<UpdateOworDto> data)
        {
            var updateDoc = data.Object;
            MethodResponse<IActionResult> result = new MethodResponse<IActionResult>();
            try
            {

                _productionOrdersService.UpdateDate( updateDoc);
                
                result = new MethodResponse<IActionResult>(true, HttpWebResponseHelper.CreateGoodHttpResponse());
                return result.ResponseObject;
            }
            catch (Exception e)
            {
                result = new MethodResponse<IActionResult>(false, HttpWebResponseHelper.CreateBadHttpResponse(e), e.Message);
                Logger.Log(e.Message + $" UserId: {data.User.Id} UserName: {data.User.UserName}");
                return result.ResponseObject;
            }
            finally
            {

                UserHelper.SaveUserAction(new UserHistory() { AppName = data.AppName, ActionName = data.MethodName, Definition = $"DocEntries:{updateDoc.DocEntry} {result.ResponseMessage}", Succeed = result.Succeed, UserId = data.User.Id });

            }
        }
        [HttpPut]
        [Route("ChangeRoutingDocument")]
        public IActionResult ChangeRoutingDocument([FromBody] UniversalDto<UpdateOworDto> data)
        {
            MethodResponse<IActionResult> result = new MethodResponse<IActionResult>();
            var updateDoc = data.Object;
            try
            {


                _productionOrdersService.ChangeRoutingDocument( updateDoc);
                
                result = new MethodResponse<IActionResult>(true, HttpWebResponseHelper.CreateGoodHttpResponse());
                return result.ResponseObject;
            }
            catch (Exception e)
            {
                result = new MethodResponse<IActionResult>(false, HttpWebResponseHelper.CreateBadHttpResponse(e), e.Message);
                Logger.Log(e.Message + $" UserId: {data.User.Id} UserName: {data.User.UserName}");
                return result.ResponseObject;
            }
            finally
            {
                UserHelper.SaveUserAction(new UserHistory() { AppName = data.AppName, ActionName = data.MethodName, Definition = $"DocEntry:{updateDoc.DocEntry} {result.ResponseMessage}", Succeed = result.Succeed, UserId = data.User.Id });

            }
        }


        [HttpPut]
        [Route("StartNesting")]
        public IActionResult StartNesting([FromBody] UniversalDto<NestingDocumentDTO> data)
        {

            MethodResponse<IActionResult> result = new MethodResponse<IActionResult>();
            var doc = data.Object;
            try
            {
                _floorFeedBackService.ReleaseNesting(doc.DocEntry);
                result = new MethodResponse<IActionResult>(true, HttpWebResponseHelper.CreateGoodHttpResponse());
                return result.ResponseObject;
            }
            catch (Exception e)
            {
                result = new MethodResponse<IActionResult>(false, HttpWebResponseHelper.CreateBadHttpResponse(e), e.Message);
                Logger.Log(e.Message + $" UserId: {data.User.Id} UserName: {data.User.UserName}");
                return result.ResponseObject;
            }
            finally
            {
                UserHelper.SaveUserAction(new UserHistory() { AppName = data.AppName, ActionName = data.MethodName, Definition = $"DocEntry:{doc.DocEntry} {result.ResponseMessage}", Succeed = result.Succeed, UserId = data.User.Id });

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

                _floorFeedBackService.AddOporReleaseQtyForSaw(doc);
                result = new MethodResponse<IActionResult>(true, HttpWebResponseHelper.CreateGoodHttpResponse());
                return result.ResponseObject;
            }
            catch (Exception e)
            {
                result = new MethodResponse<IActionResult>(false, HttpWebResponseHelper.CreateBadHttpResponse(e), e.Message);
                Logger.Log(e.Message + $" UserId: {data.User.Id} UserName: {data.User.UserName}");
                return result.ResponseObject;
            }
            finally
            {
                UserHelper.SaveUserAction(new UserHistory() { AppName = data.AppName, ActionName = data.MethodName, Definition = $"DocEntry:{doc.DocEntry} {result.ResponseMessage}", Succeed = result.Succeed, UserId = data.User.Id });

            }
        }
        //saw nesting
        [HttpPost]
        [Route("CreateNesting")]
        public IActionResult CreateNesting([FromBody] UniversalDto<GenerateNestingDTO> data)
        {
            var doc = data.Object;
            MethodResponse<IActionResult> result = new MethodResponse<IActionResult>();
            try
            {

                _floorFeedBackService.CreateNesting(doc);
                result = new MethodResponse<IActionResult>(true, HttpWebResponseHelper.CreateGoodHttpResponse());
                return result.ResponseObject;
            }
            catch (Exception e)
            {
                result = new MethodResponse<IActionResult>(false, HttpWebResponseHelper.CreateBadHttpResponse(e), e.Message);
                return result.ResponseObject;
            }
            finally
            {
                UserHelper.SaveUserAction(new UserHistory() { AppName = "MIC", Definition = $"DocEntry Document type: {doc.NumAtCard}  Comment: {result.ResponseMessage}", Succeed = result.Succeed, UserId = doc.UserId });

            }
        }

        //after nesting workorder
        [HttpPost]
        [Route("CreateWorkOrderAfterNestingCreation")]
        public IActionResult CreateWorkOrderAfterNestingCreation([FromBody] UniversalDto<GenerateProductionOrdersDto> data)
        {

            var generateDto = data.Object;
            MethodResponse<IActionResult> result = new MethodResponse<IActionResult>();
            try
            {

                _floorFeedBackService.CreateWorkOrderAfterNestingCreation(generateDto);
                result = new MethodResponse<IActionResult>(true, HttpWebResponseHelper.CreateGoodHttpResponse());
                return result.ResponseObject;
            }
            catch (Exception e)
            {
                result = new MethodResponse<IActionResult>(false, HttpWebResponseHelper.CreateBadHttpResponse(e), e.Message);
                return result.ResponseObject;
            }
            finally
            {
                UserHelper.SaveUserAction(new UserHistory() { AppName = "MIC", Definition = $"DocEntry Document type {generateDto.Father}  Comment: {result.ResponseMessage}", Succeed = result.Succeed });

            }
        }
        [HttpPost]
        [Route("CompleteNesting")]
        public IActionResult CompleteNesting(UniversalDto<ProductionOrdersModel> data)
        {
            MethodResponse<IActionResult> result = new MethodResponse<IActionResult>();
            int docEntry = data.Object.DocEntry;
            try
            {

                //double qty = OworService.Instance.GetDoc(docEntry).PlannedQuantity;
                //KeyValuePair<bool, string> result1 = OworService.Instance.AddReleaseQty(docEntry, itemCode, stageId, qty, userId);
                _floorFeedBackService.CompleteNesting(docEntry);
                result = new MethodResponse<IActionResult>(true, HttpWebResponseHelper.CreateGoodHttpResponse());
                return result.ResponseObject;
            }
            catch (Exception e)
            {
                result = new MethodResponse<IActionResult>(false, HttpWebResponseHelper.CreateBadHttpResponse(e), e.Message);
                return result.ResponseObject;
            }
            finally
            {
                UserHelper.SaveUserAction(new UserHistory() { AppName = "MIC", Definition = $"DocEntry {docEntry}  Comment: {result.ResponseMessage}", Succeed = result.Succeed });

            }
        }




    }
}
