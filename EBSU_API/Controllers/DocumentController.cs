using EBSU_API.Services;


using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EBSU_API.DAO;
using EBSU_API.Helpers;
using EBSU_API.Services.SapDocServices;
using EBSU_API.Services.SapDocServices.Interface;
using EBSU_API.Services.SapDocServices.SapDocLinesServices;
using EBSUStandardLibrary.MDL;
using EBSUStandardLibrary.MDL.SapModel;
using EBSUStandardLibrary.Models.DataWareHouseModels;
using EBSUStandardLibrary.Utilities;
using EBSUStandardLibrary.Utilities.Converter;
using EBSUStandardLibrary.Utilities.Helper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using SAPbobsCOM;

namespace EBSU_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DocumentController : Controller
    {
        private readonly IInmemoryDao _inmemoryDao;
        private readonly IDocumentService _documentService;
        private readonly IDocumentLineService _documentLineService;

        public DocumentController(IInmemoryDao inmemoryDao, IDocumentService documentService, IDocumentLineService documentLineService)
        {
            _inmemoryDao = inmemoryDao;
            _documentService = documentService;
            _documentLineService = documentLineService;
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
                using CustomCompany connectionCompany = ConnectionFactory.Instance.GetLooseCompany();
                Company EBSU = connectionCompany.company;
                var sapDoc = _documentService.CreateDoc(EBSU, doc);
                _documentLineService.AddLinesToDocument(sapDoc, doc.Lines);
                _documentService.Add(EBSU, sapDoc);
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
        [Route("AddLinesToDoc")]
        public IActionResult AddLinesToDoc([FromBody] UniversalDto<DocumentModel> data)
        {
            MethodResponse<IActionResult> result = new MethodResponse<IActionResult>();
            var doc = data.Object;
            try
            {
                using CustomCompany connectionCompany = ConnectionFactory.Instance.GetLooseCompany();
                Company EBSU = connectionCompany.company;
                var sapDoc = _documentService.GetDoc(EBSU, SAPBoObjectConverter.ToBoObjectTypes(doc.ObjectType), doc.DocEntry);
                if (doc.Lines != null)
                {
                    _documentLineService.AddLinesToDocument(sapDoc, doc.Lines);
                }

                _documentService.Update(EBSU, sapDoc);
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
                using CustomCompany connectionCompany = ConnectionFactory.Instance.GetLooseCompany();
                Company EBSU = connectionCompany.company;

                var sapDoc = _documentService.GetDoc(EBSU, SAPBoObjectConverter.ToBoObjectTypes(doc.ObjectType), doc.DocEntry);
                string definition = "";
                if (doc.Lines != null)
                {
                    _documentLineService.RemoveLinesOfDocument(sapDoc, doc.Lines);
                    for (var i = 0; i < doc.Lines.Count; i++)
                    {
                        definition += $"DocEntry: {doc.DocEntry}, {doc.ObjectType}  - ItemCode: {doc.Lines[i].ItemCode} - Line removed ||";
                    }
                }
                _documentService.Update(EBSU, sapDoc);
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
                using CustomCompany connectionCompany = ConnectionFactory.Instance.GetLooseCompany();
                Company EBSU = connectionCompany.company;
        
                var sapDoc = _documentService.GetDoc(EBSU, SAPBoObjectConverter.ToBoObjectTypes(doc.ObjectType), doc.DocEntry);
                string definition = "";
                _documentLineService.UpdateLines(sapDoc, doc.Lines);
                for (var i = 0; i < doc.Lines.Count; i++)
                {
                    definition += $"DocEntry: {doc.DocEntry}, {doc.ObjectType}  - ItemCode: {doc.Lines[i].ItemCode} - Quantity changed to {doc.Lines[i].Quantity} ||";
                }
                _documentService.Update(EBSU, sapDoc);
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
                using CustomCompany connectionCompany = ConnectionFactory.Instance.GetLooseCompany();
                Company EBSU = connectionCompany.company;
                var sapDoc = _documentService.GetDoc(EBSU, SAPBoObjectConverter.ToBoObjectTypes(doc.ObjectType), doc.DocEntry);
                _documentService.UpdateDocStatus(sapDoc, doc.Status);
                _documentService.Update(EBSU, sapDoc);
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
                using CustomCompany connectionCompany = ConnectionFactory.Instance.GetLooseCompany();
                Company EBSU = connectionCompany.company;
                var sapDoc = _documentService.GetDoc(EBSU, SAPBoObjectConverter.ToBoObjectTypes(doc.ObjectType), doc.DocEntry);
                _documentService.PendingApproval(sapDoc);
                _documentService.Update(EBSU, sapDoc);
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
        //[Route("GetDoc/{docEntry}/{docType}")]
        //public IActionResult GetDoc(int docEntry, string docType)
        //{
        //    return Ok(WebHelper.Instance.SerializeObject(_documentService.GetDocDto( docEntry, docType)));
        //}




        [HttpPost]
        [Route("AddQtyToOpor")]
        public IActionResult AddQtyToOpor([FromBody] UniversalDto<DocumentModel> data)
        {
            
            MethodResponse<IActionResult> result = new MethodResponse<IActionResult>();
            var doc = data.Object;
            try
            {
                using CustomCompany connectionCompany = ConnectionFactory.Instance.GetLooseCompany();
                Company EBSU = connectionCompany.company;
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
                using CustomCompany connectionCompany = ConnectionFactory.Instance.GetLooseCompany();
                Company EBSU = connectionCompany.company;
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
                using CustomCompany connectionCompany = ConnectionFactory.Instance.GetLooseCompany();
                Company EBSU = connectionCompany.company;
               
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
                using CustomCompany connectionCompany = ConnectionFactory.Instance.GetLooseCompany();
                Company EBSU = connectionCompany.company;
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
        //[HttpPost]
        //[Route("CreateDraftDocWithBaseDocForDeliveryNote")]
        //public IActionResult CreateDraftDocWithBaseDocForDeliveryNote([FromBody] UniversalDto<DocumentModel> data)
        //{
        //    MethodResponse<IActionResult> result = new MethodResponse<IActionResult>();
        //    var doc = data.Object;
        //    try
        //    {
        //        using CustomCompany connectionCompany = ConnectionFactory.Instance.GetLooseCompany();
        //        Company EBSU = connectionCompany.company;
        //        _documentService.CreateDraftDocForDeliveryNote(EBSU, doc);
        //        result = new MethodResponse<IActionResult>(true, HttpWebResponseHelper.CreateGoodHttpResponse());
        //        return result.ResponseObject;
        //    }
        //    catch (Exception e)
        //    {
        //        result = new MethodResponse<IActionResult>(false, HttpWebResponseHelper.CreateBadHttpResponse(e));
        //        Logger.Log(e.Message + $" UserId: {data.User.UserCode} UserName: {data.User.UserName}");
        //        return result.ResponseObject;
        //    }
        //    finally
        //    {
        //        UserHelper.SaveUserAction(new UserHistory() { AppName = data.AppName, ActionName = data.MethodName, Definition = $"DocEntry:{doc.DocEntry} {result.ResponseMessage}", Succeed = result.Succeed, UserId = data.User.UserCode });

        //    }

        //}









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
