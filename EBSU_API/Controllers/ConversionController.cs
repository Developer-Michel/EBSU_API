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
        private Company EBSU;
        private ConnectionFactory _connectionFactory;
        public ConversionController(ConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
            CustomCompany connectionCompany = connectionFactory.GetLooseCompany();
            EBSU = connectionCompany.company;
        }
        // GET: api/<ConversionController>
        [HttpGet]
        [Route("GetConversionInfos")]
        public ActionResult Get()
        {
            return Ok(ConversionService.Instance.GetConversionInfos(EBSU));
        }

        [HttpGet]
        [Route("GetPaletteDefaultQte/{itemCode}")]
        public ActionResult Get(string itemCode)
        {

            return Ok(ConversionService.Instance.GetPaletteDefault(EBSU, itemCode));
        }

        [HttpGet]
        [Route("GetPaletteDefaultQtes")]
        public ActionResult GetDefaultPaletteQtes()
        {

            return Ok(ConversionService.Instance.GetPaletteDefaults(EBSU));
        }
    }
}
