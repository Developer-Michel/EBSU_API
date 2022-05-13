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
    public class DocumentController : ControllerBase,IDisposable
    {
        private readonly IDocumentService _documentService;
        private readonly Company EBSU;
        private readonly CustomCompany connectionCompany;

        public DocumentController(IDocumentService documentService,ConnectionFactory connectionFactory)
        {
            _documentService = documentService;
            connectionCompany = connectionFactory.GetLooseCompany();
            EBSU = connectionCompany.company;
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
                result = new MethodResponse<IActionResult>(false, HttpWebResponseHelper.CreateBadHttpResponse(e));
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
                result = new MethodResponse<IActionResult>(true, HttpWebResponseHelper.CreateGoodHttpResponse(_documentService.CreateDoc(EBSU, doc)));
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
        [Route("AddLinesToDoc")]
        public IActionResult AddLinesToDoc([FromBody] UniversalDto<DocumentModel> data)
        {
            MethodResponse<IActionResult> result = new MethodResponse<IActionResult>();
            var doc = data.Object;
            try
            {
                _documentService.AddLinesToDoc(EBSU, doc);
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
        public IActionResult RemoveLinesOfDoc([FromBody] UniversalDto<DocumentModel> data)
        {
            MethodResponse<IActionResult> result = new MethodResponse<IActionResult>();
            var doc = data.Object;
            try
            {
                string definition = "";
                doc.Lines.ForEach(x => definition += $"DocEntry: {doc.DocEntry}, {doc.ObjectType}  - ItemCode: {x.ItemCode} - Quantity changed to {x.Quantity} ||");
                _documentService.RemoveLinesOfDoc(EBSU, doc);
                result = new MethodResponse<IActionResult>(true, HttpWebResponseHelper.CreateGoodHttpResponse(definition), definition);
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
        public IActionResult UpdateDocLine([FromBody] UniversalDto<DocumentModel> data)
        {
            var doc = data.Object;
            MethodResponse<IActionResult> result = new MethodResponse<IActionResult>();
            try
            {
                string definition = "";
                doc.Lines.ForEach(x=>definition+= $"DocEntry: {doc.DocEntry}, {doc.ObjectType}  - ItemCode: {x.ItemCode} - Quantity changed to {x.Quantity} ||");
                _documentService.UpdateLinesOfDoc(EBSU,doc);
                result = new MethodResponse<IActionResult>(true, HttpWebResponseHelper.CreateGoodHttpResponse(definition));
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
        [Route("UpdateDocStatus")]
        public IActionResult UpdateDocStatus([FromBody] UniversalDto<DocumentModel> data)
        {
            var doc = data.Object;
            MethodResponse<IActionResult> result = new MethodResponse<IActionResult>();
            try
            {
                _documentService.UpdateDocStatus(EBSU,doc);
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
        public IActionResult PendingApproval([FromBody] UniversalDto<DocumentModel> data)
        {
            var doc = data.Object;
            MethodResponse<IActionResult> result = new MethodResponse<IActionResult>();
            try
            { 
                _documentService.PendingApproval(EBSU, doc);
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
        [Route("AddQtyToOpor")]
        public IActionResult AddQtyToOpor([FromBody] UniversalDto<DocumentModel> data)
        {
            
            MethodResponse<IActionResult> result = new MethodResponse<IActionResult>();
            var doc = data.Object;
            try
            {
                result = new MethodResponse<IActionResult>(true, HttpWebResponseHelper.CreateGoodHttpResponse(_documentService.GoodReceiptPo(EBSU, doc,data.User)));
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
        [Route("SaveDraftToDocument")]
        public IActionResult PushDraftToDocuments([FromBody] UniversalDto<int> data)
        {
            int docEntry = data.Object;
            MethodResponse<IActionResult> result = new MethodResponse<IActionResult>();
            try
            {
                result = new MethodResponse<IActionResult>(true, HttpWebResponseHelper.CreateGoodHttpResponse(_documentService.SaveDraftToDocuments(EBSU, docEntry)));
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
        [Route("CreateDraftDocForDeliveryNote")]
        public IActionResult CreateDraftDocForDeliveryNote([FromBody] UniversalDto<DocumentModel> data)////////////// ODLN=DeliveryNote ODRF=DraftDoc
        {
            MethodResponse<IActionResult> result = new MethodResponse<IActionResult>();
            var doc = data.Object;
            try
            {

                result = new MethodResponse<IActionResult>(true, HttpWebResponseHelper.CreateGoodHttpResponse(_documentService.CreateDraftDocForDeliveryNote(EBSU, doc)));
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
                UserHelper.SaveUserAction(new UserHistory() { AppName = data.AppName, ActionName = data.MethodName, Definition = $"DocEntry:{doc.DocEntry} DocType: {doc.ObjectType} {result.ResponseMessage}", Succeed = result.Succeed, UserId = data.User.UserCode });

            }
        }

        [HttpPost]
        [Route("AddQtyToDeliveryDraftDoc")]
        public IActionResult AddQtyToDeliveryDraftDoc([FromBody] UniversalDto<DocumentModel> data)
        {
            MethodResponse<IActionResult> result = new MethodResponse<IActionResult>();
            var doc = data.Object;
            try
            {
                _documentService.AddQtyToDeliveryDraftDoc(EBSU, doc);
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
        public void Dispose()
        {
            connectionCompany.Dispose();
        }
    }
}
