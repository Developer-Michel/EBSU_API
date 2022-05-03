using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EBSUStandardLibrary.MDL.StockTransferEntities;
using EBSU_API.Services;

namespace EBSU_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExceptionController : Controller
    {//a regarder dans transapp android
        //private readonly IException
        //[HttpPost]
        //[Route("InsertNewException")]
        //public IActionResult InsertStockTransfer([FromBody] ExceptionErrorDTO exception)
        //{
        //    Console.WriteLine(exception);
        //    return Ok(ExceptionService.Instance.addNewException(exception));
        //}
        //[HttpGet]
        //[Route("GetAllException")]
        //public IActionResult GetAllExceptionError()
        //{
        //    return Ok(ExceptionService.Instance.getAllException());
        //}
    }
}
