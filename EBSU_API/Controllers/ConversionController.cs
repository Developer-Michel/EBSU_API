using EBSU_API.Helpers;
using EBSU_API.Services;
using Microsoft.AspNetCore.Mvc;
using SAPbobsCOM;


// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860
namespace EBSU_API.Controllers
{
    /// <summary>
    /// ??????????
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class ConversionController : ControllerBase
    {
        // GET: api/<ConversionController>
        [HttpGet]
        [Route("GetConversionInfos")]
        public ActionResult Get()
        {
            using CustomCompany connectionCompany = ConnectionFactory.Instance.GetLooseCompany();
            Company EBSU = connectionCompany.company;

            return Ok(ConvesionService.Instance.GetConversionInfos(EBSU));
        }

        [HttpGet]
        [Route("GetPaletteDefaultQte/{itemCode}")]
        public ActionResult Get(string itemCode)
        {
            using CustomCompany connectionCompany = ConnectionFactory.Instance.GetLooseCompany();
            Company EBSU = connectionCompany.company;

            return Ok(ConvesionService.Instance.GetPaletteDefault(EBSU, itemCode));
        }

        [HttpGet]
        [Route("GetPaletteDefaultQtes")]
        public ActionResult GetDefaultPaletteQtes()
        {
            using CustomCompany connectionCompany = ConnectionFactory.Instance.GetLooseCompany();
            Company EBSU = connectionCompany.company;

            return Ok(ConvesionService.Instance.GetPaletteDefaults(EBSU));
        }
    }
}
