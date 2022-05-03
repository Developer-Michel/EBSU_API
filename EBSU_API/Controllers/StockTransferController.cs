using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EBSU_API.Helpers;
using EBSU_API.Services;
using EBSU_API.Services.SapDocServices;
using EBSU_API.Services.SapDocServices.DocLinesServices;
using EBSU_API.Services.SapDocServices.SapDocLinesServices;
using EBSUStandardLibrary.MDL.SapModel;
using EBSUStandardLibrary.Utilities.Converter;
using EBSUStandardLibrary.Utilities.Helper;
using SAPbobsCOM;

namespace EBSU_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StockTransferController : Controller
    {
        public StockTransferController()
        {

        }


        [HttpPost]
        [Route("CreateDoc")]
        public IActionResult CreateDoc([FromBody] DocumentModel doc)
        {
            using CustomCompany connectionCompany = ConnectionFactory.Instance.GetLooseCompany();
            Company EBSU = connectionCompany.company;

            var sapDoc = StockTransferService.Instance.CreateDoc(EBSU, doc);
            if (doc.Lines != null)
            {
                StockTransferLineService.Instance.AddLinesToDocument(sapDoc, doc.Lines);
            }
            var result = StockTransferService.Instance.AddDoc(EBSU, sapDoc, 0);
            if (result.Succeed)
            {
                return Ok(result.ResponseObject);//return the docEntry
            }
            return new ObjectResult(result.ResponseObject) { StatusCode = 512 };
        }
        [HttpPost]
        [Route("AddLinesToDoc")]
        public IActionResult AddLinesToDoc([FromBody] DocumentModel doc)
        {
            using CustomCompany connectionCompany = ConnectionFactory.Instance.GetLooseCompany();
            Company EBSU = connectionCompany.company;
            var sapDoc = StockTransferService.Instance.GetDoc(EBSU, SAPBoObjectConverter.ToBoObjectTypes(doc.ObjectType), doc.DocEntry);
            if (doc.Lines != null)
            {
                StockTransferLineService.Instance.AddLinesToDocument(sapDoc, doc.Lines);
            }

            var result = StockTransferService.Instance.UpdateDoc(EBSU, sapDoc, 0);
            if (result.Succeed)
            {

                return Ok(WebHelper.Instance.SerializeObject(result.ResponseObject));
            }
            return new ObjectResult(result.ResponseObject) { StatusCode = 512 };
        }
        [HttpDelete]
        [Route("RemoveLinesOfDoc")]
        public IActionResult RemoveLinesOfDoc([FromBody] DocumentModel doc)
        {
            using CustomCompany connectionCompany = ConnectionFactory.Instance.GetLooseCompany();
            Company EBSU = connectionCompany.company;
            StockTransfer sapDoc = StockTransferService.Instance.GetDoc(EBSU, SAPBoObjectConverter.ToBoObjectTypes(doc.ObjectType), doc.DocEntry);
            if (doc.Lines != null)
            {
                StockTransferLineService.Instance.RemoveLinesOfDocument(sapDoc, doc.Lines);
            }

            var result = StockTransferService.Instance.UpdateDoc(EBSU, sapDoc, 0);
            if (result.Succeed)
            {

                return Ok(WebHelper.Instance.SerializeObject(result.ResponseObject));
            }
            return new ObjectResult(result.ResponseObject) { StatusCode = 512 };
        }
        [HttpPut]
        [Route("UpdateDocLine")]
        public IActionResult UpdateDocLine([FromBody] DocumentModel doc)
        {
            using CustomCompany connectionCompany = ConnectionFactory.Instance.GetLooseCompany();
            Company EBSU = connectionCompany.company;
            var sapDoc = StockTransferService.Instance.GetDoc(EBSU, SAPBoObjectConverter.ToBoObjectTypes(doc.ObjectType), doc.DocEntry);
            if (doc.Lines != null)
            {
                StockTransferLineService.Instance.UpdateLines(sapDoc, doc.Lines);
            }

            var result = StockTransferService.Instance.UpdateDoc(EBSU, sapDoc, 0);
            if (result.Succeed)
            {

                return Ok(WebHelper.Instance.SerializeObject(result.ResponseObject));//return the docEntry
            }
            return new ObjectResult(result.ResponseObject) { StatusCode = 512 };
        }
        [HttpPut]
        [Route("UpdateDocStatus")]
        public IActionResult UpdateDocStatus([FromBody] DocumentModel doc)
        {
            using CustomCompany connectionCompany = ConnectionFactory.Instance.GetLooseCompany();
            Company EBSU = connectionCompany.company;
            var sapDoc = StockTransferService.Instance.GetDoc(EBSU, SAPBoObjectConverter.ToBoObjectTypes(doc.ObjectType), doc.DocEntry);
            StockTransferService.Instance.UpdateDocStatus(sapDoc, doc.Status);

            var result = StockTransferService.Instance.UpdateDoc(EBSU, sapDoc, 0);
            if (result.Succeed)
            {

                return Ok(WebHelper.Instance.SerializeObject(result.ResponseObject));//return the docEntry
            }
            return new ObjectResult(result.Succeed) { StatusCode = 512 };
        }
        [HttpPut]
        [Route("PendingApproval")]
        public IActionResult PendingApproval([FromBody] DocumentModel doc)
        {
            using CustomCompany connectionCompany = ConnectionFactory.Instance.GetLooseCompany();
            Company EBSU = connectionCompany.company;
            var sapDoc = StockTransferService.Instance.GetDoc(EBSU, SAPBoObjectConverter.ToBoObjectTypes(doc.ObjectType), doc.DocEntry);
            StockTransferService.Instance.PendingApproval(sapDoc);
            var result = StockTransferService.Instance.UpdateDoc(EBSU, sapDoc, 0);
            if (result.Succeed)
            {

                return Ok(WebHelper.Instance.SerializeObject(result.ResponseObject));//return the docEntry
            }
            return new ObjectResult(result.ResponseObject) { StatusCode = 512 };
        }
    }
}
