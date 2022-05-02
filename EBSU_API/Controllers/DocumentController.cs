using EBSU_API.Services;


using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EBSU_API.DAO;
using EBSU_API.Helpers;
using EBSU_API.Models.DataWareHouseModels;
using EBSU_API.Services.SapDocServices;
using EBSU_API.Services.SapDocServices.SapDocLinesServices;
using EBSUStandardLibrary.MDL;
using EBSUStandardLibrary.MDL.DocModel;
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
        [HttpGet]
        [Route("RefreshLowData")]
        public IActionResult RefreshLowData()
        {
            InMemoryDao.Instance.RefreshLowData();
            return Ok(WebHelper.Instance.SerializeObject("done"));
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
                var sapDoc = DocumentService.Instance.CreateDoc(EBSU, doc);
                if (doc.Lines != null)
                {
                    DocLineService.Instance.AddLinesToDocument(sapDoc, doc.Lines);
                }
                DocumentService.Instance.Add(EBSU, sapDoc);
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
                var sapDoc = DocumentService.Instance.GetDoc(EBSU, SAPBoObjectConverter.ToBoObjectTypes(doc.ObjectType), doc.DocEntry);
                if (doc.Lines != null)
                {
                    DocLineService.Instance.AddLinesToDocument(sapDoc, doc.Lines);
                }

                DocumentService.Instance.Update(EBSU, sapDoc);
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

                var sapDoc = DocumentService.Instance.GetDoc(EBSU, SAPBoObjectConverter.ToBoObjectTypes(doc.ObjectType), doc.DocEntry);
                string definition = "";
                if (doc.Lines != null)
                {
                    DocLineService.Instance.RemoveLinesOfDocument(sapDoc, doc.Lines);
                    for (var i = 0; i < doc.Lines.Count; i++)
                    {
                        definition += $"DocEntry: {doc.DocEntry}, {doc.ObjectType}  - ItemCode: {doc.Lines[i].ItemCode} - Line removed ||";
                    }
                }
                DocumentService.Instance.Update(EBSU, sapDoc);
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
        
                var sapDoc = DocumentService.Instance.GetDoc(EBSU, SAPBoObjectConverter.ToBoObjectTypes(doc.ObjectType), doc.DocEntry);
                string definition = "";
                if (doc.Lines != null)
                {
                    DocLineService.Instance.UpdateLines(sapDoc, doc.Lines);
                    for (var i = 0; i < doc.Lines.Count; i++)
                    {
                        definition += $"DocEntry: {doc.DocEntry}, {doc.ObjectType}  - ItemCode: {doc.Lines[i].ItemCode} - Quantity changed to {doc.Lines[i].Quantity} ||";
                    }
                }


                DocumentService.Instance.Update(EBSU, sapDoc);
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
                var sapDoc = DocumentService.Instance.GetDoc(EBSU, SAPBoObjectConverter.ToBoObjectTypes(doc.ObjectType), doc.DocEntry);
                DocumentService.Instance.UpdateDocStatus(sapDoc, doc.Status);

                DocumentService.Instance.Update(EBSU, sapDoc);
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
                var sapDoc = DocumentService.Instance.GetDoc(EBSU, SAPBoObjectConverter.ToBoObjectTypes(doc.ObjectType), doc.DocEntry);
                DocumentService.Instance.PendingApproval(sapDoc);
                DocumentService.Instance.Update(EBSU, sapDoc);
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
        [Route("GetExpectedNewRoutingProductionOrder/{docEntry}/{date}/{typeofRouting}")]
        public IActionResult GetExpectedNewRoutingProductionOrder(int docEntry, DateTime date, char typeOfRouting = 'S')
        {
            using CustomCompany connectionCompany = ConnectionFactory.Instance.GetLooseCompany();
            Company EBSU = connectionCompany.company;
            return Ok(WebHelper.Instance.SerializeObject(FloorFeedBackService.Instance.GetExpectedNewRoutingProductionOrder(EBSU, docEntry, date, typeOfRouting)));
        }
        [HttpGet]
        [Route("GetDoc/{docEntry}/{docType}")]
        public IActionResult GetDoc(int docEntry, string docType)
        {
            return Ok(WebHelper.Instance.SerializeObject(DocumentService.Instance.GetDocDto( docEntry, docType)));
        }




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
                result = new MethodResponse<IActionResult>(true, HttpWebResponseHelper.CreateGoodHttpResponse(DocumentService.Instance.AddQtyToOpor(EBSU, doc,data.User)));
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
                result = new MethodResponse<IActionResult>(true, HttpWebResponseHelper.CreateGoodHttpResponse(DocumentService.Instance.SaveDraftToDocuments(EBSU, docEntry)));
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
               
                result = new MethodResponse<IActionResult>(true, HttpWebResponseHelper.CreateGoodHttpResponse(DocumentService.Instance.CreateDraftDocForDeliveryNote(EBSU, doc)));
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
                DocumentService.Instance.AddQtyToDeliveryDraftDoc(EBSU, doc);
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
        [Route("CreateDraftDocWithBaseDocForDeliveryNote")]
        public IActionResult CreateDraftDocWithBaseDocForDeliveryNote([FromBody] UniversalDto<DocumentModel> data)
        {
            MethodResponse<IActionResult> result = new MethodResponse<IActionResult>();
            var doc = data.Object;
            try
            {
                using CustomCompany connectionCompany = ConnectionFactory.Instance.GetLooseCompany();
                Company EBSU = connectionCompany.company;
                OdrfService.Instance.CreateDraftDocForDeliveryNote(EBSU, doc);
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











        // Cédryk side for now

        [HttpGet]
        [Route("GetProductionOrder/{docEntry}")]
        public IActionResult GetProductionOrder(int docEntry)
        {
            using CustomCompany connectionCompany = ConnectionFactory.Instance.GetLooseCompany();
            Company EBSU = connectionCompany.company;

            return Ok(WebHelper.Instance.SerializeObject(DocumentService.Instance.GetProductionOrder(EBSU, docEntry)));
        }

        [HttpGet]
        [Route("GetReleasedProductionOrders")]
        public IActionResult GetReleasedProductionOrders()
        {
            using CustomCompany connectionCompany = ConnectionFactory.Instance.GetLooseCompany();
            Company EBSU = connectionCompany.company;

            return Ok(WebHelper.Instance.SerializeObject(DocumentService.Instance.GetReleasedProductionOrders(EBSU)));
        }


        [HttpGet]
        [Route("GetReleasedProductionOrders/{whsCode}")]
        public IActionResult GetReleasedProductionOrders(string whsCode)
        {
            using CustomCompany connectionCompany = ConnectionFactory.Instance.GetLooseCompany();
            Company EBSU = connectionCompany.company;

            return Ok(WebHelper.Instance.SerializeObject(DocumentService.Instance.GetReleasedProductionOrders(EBSU, whsCode)));
        }
    }
}
