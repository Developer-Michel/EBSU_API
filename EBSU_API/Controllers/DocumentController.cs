using EBSU_API.Helpers;
using EBSU_API.Services.SapDocServices.Interface;
using EBSUStandardLibrary.MDL;
using EBSUStandardLibrary.MDL.SapModel;
using EBSUStandardLibrary.Models.DataWareHouseModels;
using EBSUStandardLibrary.Utilities;
using EBSUStandardLibrary.Utilities.Helper;
using Microsoft.AspNetCore.Connections;
using Microsoft.AspNetCore.Mvc;
using SAPbobsCOM;

namespace EBSU_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DocumentController : ControllerBase
    {
        private readonly IDocumentService _documentService;

        public DocumentController(IDocumentService documentService)
        {
            _documentService = documentService;
        }

        [HttpGet]
        [Route("RefreshLowData")]
        public IActionResult RefreshLowData()
        {
            MethodResponse<IActionResult> result = new MethodResponse<IActionResult>();
            try
            {
             

                result = new MethodResponse<IActionResult>(true, HttpWebResponseHelper.CreateGoodHttpResponse());
                return result.ResponseObject;
            }
            catch (Exception e)
            {
                result = new MethodResponse<IActionResult>(false, HttpWebResponseHelper.CreateBadHttpResponse(e), e.Message);
                Logger.Log(e.Message);
                return result.ResponseObject;
            }
        }
        [HttpPost]
        [Route("CreateDoc")]
        public IActionResult CreateDoc([FromBody] UniversalDto<DocumentModel> data)
        {
            MethodResponse<IActionResult> result = new MethodResponse<IActionResult>();
            var doc = data.Object;
            try
            {
                result = new MethodResponse<IActionResult>(true, HttpWebResponseHelper.CreateGoodHttpResponse(_documentService.CreateDoc(doc)));
                return result.ResponseObject;
            }
            catch (Exception e)
            {
                result = new MethodResponse<IActionResult>(false, HttpWebResponseHelper.CreateBadHttpResponse(e),responseMessage: e.Message);
                Logger.Log(e.Message + $" UserId: {data.User.Id} UserName: {data.User.UserName}");
                return result.ResponseObject;
            }
            finally
            {
                UserHelper.SaveUserAction(new UserHistory() { AppName = data.AppName, ActionName = data.MethodName, Definition = $"DocEntry:{doc.DocEntry} {result.ResponseMessage}", Succeed = result.Succeed, UserId = data.User.Id });

            }
        }
        [HttpPost]
        [Route("AddLinesToDoc")]
        public IActionResult AddLinesToDoc([FromBody] UniversalDto<DocumentModel> data)
        {
            MethodResponse<IActionResult> result = new MethodResponse<IActionResult>();
            var doc = data.Object;
            try
            {
                _documentService.AddLinesToDoc( doc);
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
        [HttpDelete]
        [Route("RemoveLinesOfDoc")]
        public IActionResult RemoveLinesOfDoc([FromBody] UniversalDto<DocumentModel> data)
        {
            MethodResponse<IActionResult> result = new MethodResponse<IActionResult>();
            var doc = data.Object;
            try
            {
                string definition = "";
                doc.Lines.ForEach(x => definition += $"DocEntry: {doc.DocEntry}, {doc.ObjectType}  - ItemCode: {x.ItemCode} - Quantity changed to {x.Quantity} ||");
                _documentService.RemoveLinesOfDoc(doc);
                result = new MethodResponse<IActionResult>(true, HttpWebResponseHelper.CreateGoodHttpResponse(definition), definition);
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
        [Route("UpdateDocLines")]
        public IActionResult UpdateDocLines([FromBody] UniversalDto<DocumentModel> data)
        {
            var doc = data.Object;
            MethodResponse<IActionResult> result = new MethodResponse<IActionResult>();
            try
            {
                string definition = "";
                doc.Lines.ForEach(x=>definition+= $"DocEntry: {doc.DocEntry}, {doc.ObjectType}  - ItemCode: {x.ItemCode} - Quantity changed to {x.Quantity} ||");
                _documentService.UpdateLinesOfDoc(doc);
                result = new MethodResponse<IActionResult>(true, HttpWebResponseHelper.CreateGoodHttpResponse(definition));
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
        [Route("UpdateDocStatus")]
        public IActionResult UpdateDocStatus([FromBody] UniversalDto<DocumentModel> data)
        {
            var doc = data.Object;
            MethodResponse<IActionResult> result = new MethodResponse<IActionResult>();
            try
            {
                _documentService.UpdateDocStatus(doc);
                result = new MethodResponse<IActionResult>(true, HttpWebResponseHelper.CreateGoodHttpResponse());
                return result.ResponseObject;
            }
            catch (Exception e)
            {
                result = new MethodResponse<IActionResult>(false, HttpWebResponseHelper.CreateBadHttpResponse(e),e.Message);
                Logger.Log(e.Message + $" UserId: {data.User.Id} UserName: {data.User.UserName}");
                return result.ResponseObject;
            }
            finally
            {
                UserHelper.SaveUserAction(new UserHistory() { AppName = data.AppName, ActionName = data.MethodName, Definition = $"DocEntry:{doc.DocEntry} {result.ResponseMessage}", Succeed = result.Succeed, UserId = data.User.Id });

            }

        }
        [HttpPut]
        [Route("PendingApproval")]
        public IActionResult PendingApproval([FromBody] UniversalDto<DocumentModel> data)
        {
            var doc = data.Object;
            MethodResponse<IActionResult> result = new MethodResponse<IActionResult>();
            try
            { 
                _documentService.PendingApproval(doc);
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
        [Route("CreateGoodReceiptPo")]
        public IActionResult CreateGoodReceiptPo([FromBody] UniversalDto<DocumentModel> data)
        {
            
            MethodResponse<IActionResult> result = new MethodResponse<IActionResult>();
            var doc = data.Object;
            try
            {
                result = new MethodResponse<IActionResult>(true, HttpWebResponseHelper.CreateGoodHttpResponse(_documentService.GoodReceiptPo(doc,data.User)));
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
        [Route("PushDraftToDocuments")]
        public IActionResult PushDraftToDocuments([FromBody] UniversalDto<DocumentModel> data)
        {
            int docEntry = data.Object.DocEntry;
            MethodResponse<IActionResult> result = new MethodResponse<IActionResult>();
            try
            {
                result = new MethodResponse<IActionResult>(true, HttpWebResponseHelper.CreateGoodHttpResponse(_documentService.SaveDraftToDocuments( docEntry)));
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

        [HttpPost]
        [Route("CreateDraftDocForDeliveryNote")]
        public IActionResult CreateDraftDocForDeliveryNote([FromBody] UniversalDto<DocumentModel> data)////////////// ODLN=DeliveryNote ODRF=DraftDoc
        {
            MethodResponse<IActionResult> result = new MethodResponse<IActionResult>();
            var doc = data.Object;
            try
            {

                result = new MethodResponse<IActionResult>(true, HttpWebResponseHelper.CreateGoodHttpResponse(_documentService.CreateDraftDocForDeliveryNote(doc)));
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
                UserHelper.SaveUserAction(new UserHistory() { AppName = data.AppName, ActionName = data.MethodName, Definition = $"DocEntry:{doc.DocEntry} DocType: {doc.ObjectType} {result.ResponseMessage}", Succeed = result.Succeed, UserId = data.User.Id });

            }
        }

        [HttpPost]
        [Route("CreateDraftDocForPurchaseDeliveryNote")]
        public IActionResult CreateDraftDocForPurchaseDeliveryNote([FromBody] UniversalDto<DocumentModel> data)////////////// ODLN=DeliveryNote ODRF=DraftDoc
        {
            MethodResponse<IActionResult> result = new MethodResponse<IActionResult>();
            var doc = data.Object;
            try
            {

                result = new MethodResponse<IActionResult>(true, HttpWebResponseHelper.CreateGoodHttpResponse(_documentService.CreateDocForPurchaseDeliveryNote(doc)));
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
                UserHelper.SaveUserAction(new UserHistory() { AppName = data.AppName, ActionName = data.MethodName, Definition = $"DocEntry:{doc.DocEntry} DocType: {doc.ObjectType} {result.ResponseMessage}", Succeed = result.Succeed, UserId = data.User.Id });

            }
        }

        [HttpPut]
        [Route("AddQtyToDeliveryDraftDoc")]
        public IActionResult AddQtyToDeliveryDraftDoc([FromBody] UniversalDto<DocumentModel> data)
        {
            MethodResponse<IActionResult> result = new MethodResponse<IActionResult>();
            var doc = data.Object;
            try
            {
                _documentService.AddQtyToDeliveryDraftDoc(doc);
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









        //////////////////////////////////////////////////////////////////////////to change

        // Cédryk side for now

        //[HttpGet]
        //[Route("GetProductionOrder/{docEntry}")]
        //public IActionResult GetProductionOrder(int docEntry)
        //{
        //    using CustomCompany connectionCompany = ConnectionFactory.Instance.GetLooseCompany();
        //    Company EBSU = connectionCompany.company;

        //    return Ok(WebHelper.Instance.SerializeObject(_documentService.GetProductionOrder(EBSU, docEntry)));
        //}

        //[HttpGet]
        //[Route("GetReleasedProductionOrders")]
        //public IActionResult GetReleasedProductionOrders()
        //{
        //    using CustomCompany connectionCompany = ConnectionFactory.Instance.GetLooseCompany();
        //    Company EBSU = connectionCompany.company;

        //    return Ok(WebHelper.Instance.SerializeObject(DocumentService.Instance.GetReleasedProductionOrders(EBSU)));
        //}


        //[HttpGet]
        //[Route("GetReleasedProductionOrders/{whsCode}")]
        //public IActionResult GetReleasedProductionOrders(string whsCode)
        //{
        //    using CustomCompany connectionCompany = ConnectionFactory.Instance.GetLooseCompany();
        //    Company EBSU = connectionCompany.company;

        //    return Ok(WebHelper.Instance.SerializeObject(DocumentService.Instance.GetReleasedProductionOrders(EBSU, whsCode)));
        //}
    }
}
