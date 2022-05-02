using EBSU_API.Helpers;
using EBSUStandardLibrary.Utilities;
using EBSUStandardLibrary.MDL;
using iText.Html2pdf;
using iText.Kernel.Pdf;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using SAPbobsCOM;
using Syncfusion.Windows.Forms.PdfViewer;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EBSU_API.Controllers
{
    [Route("api/[controller]")]
    //[ApiController]
    public class PackingController : Controller
    {
        private readonly ILogger<PackingController> _logger;

        string dir = "";

        //public PackingController()
        //{
        //    IServiceCollection services = new ServiceCollection();
        //    var serviceProvider = services.BuildServiceProvider();
        //    var _Environment = (IWebHostEnvironment)serviceProvider.GetService(typeof(IWebHostEnvironment));
        //    _logger = (ILogger<PackingController>)serviceProvider.GetService(typeof(ILogger<PackingController>));
        //    dir = _Environment.ContentRootPath + "\\PdfFile";
        //}

        public PackingController(ILogger<PackingController> logger, IWebHostEnvironment _Environment)
        {
            _logger = logger;
            dir = _Environment.ContentRootPath + "\\PdfFile";
            //_Environment.WebRootPath = "~\\Content";
        }
        //
        //PrintPackingSlip2(string ref2, string EmployeeName, string PrinterName)
        //{
        //    ILogger
        //}
        // GET: PrintController
        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        [Route("PrintPackingSlip/{ref2}/{EmployeeName}/{PrinterName}")]
        public IActionResult PrintPackingSlip(string ref2, string EmployeeName, string PrinterName)
        {
            //try
            //{

            using CustomCompany connectionCompany = ConnectionFactory.Instance.GetLooseCompany();
            Company company = connectionCompany.company;

            Recordset Rset = (Recordset)company.GetBusinessObject(BoObjectTypes.BoRecordset);

                Rset.DoQuery($"Select * from OWTR where ref2 = \'{ref2}\'");

                StockTransfer transfer = (StockTransfer)company.GetBusinessObject(BoObjectTypes.oStockTransfer);

                transfer.GetByKey(int.Parse(Rset.Fields.Item("DocNum").Value.ToString()));


                //string ipAddress = "";
                //string dir = "";
                if (transfer.Reference2 == ref2)
                {
                    //ipAddress = HttpContext.Features.Get<IHttpConnectionFeature>()?.RemoteIpAddress.ToString();

                    //dir = System.Web.HttpContext.Current.Server.MapPath("\\PdfFile");

                    //generate pdf from html
                    ViewBag.transNum = transfer.DocNum;
                    ViewBag.transDate = transfer.StartDeliveryDate;
                    ViewBag.transPar = EmployeeName;
                    //ViewBag.transFrom = transfer.FromWharehouse;
                    ViewBag.transFrom = transfer.FromWarehouse;
                    ViewBag.transTo = transfer.ToWarehouse;
                    ViewBag.transReciveDate = transfer.EndDeliveryDate;

                    List<SlipItem> list = new List<SlipItem>();
                    for (int i = 0; i < transfer.Lines.Count; i++)
                    {
                        transfer.Lines.SetCurrentLine(i);

                        list.Add(new SlipItem()
                        {
                            Code = transfer.Lines.ItemCode,
                            Description = transfer.Lines.ItemDescription,
                            Qty = transfer.Lines.Quantity.ToString(),
                            UOM = $"{transfer.Lines.UnitsOfMeasurment} {transfer.Lines.UoMCode}"
                        });
                    }

                    ViewBag.tableContent = list;

                    string html = PdfHelper.RenderViewAsync(this, "PackingSlip").Result;

                    string p = Path.Combine(dir, "test5.pdf");
                    System.IO.File.Create(Path.Combine(dir, "test5.pdf")).Close();
                    PdfWriter pw = new PdfWriter(Path.Combine(dir, "test5.pdf"));

                    ConverterProperties properties = new ConverterProperties();
                    properties.SetBaseUri($"{this.Request.Scheme}://{this.Request.Host}{this.Request.PathBase}");

                    HtmlConverter.ConvertToPdf(html, pw, properties);


                    //print pdf
                    PdfDocumentView pdfViwer = new PdfDocumentView();
                    pdfViwer.Load(Path.Combine(dir, "test5.pdf"));
                    PrintDialog dialog = new PrintDialog();
                    dialog.AllowPrintToFile = true;
                    dialog.AllowSomePages = true;
                    dialog.AllowCurrentPage = true;
                    dialog.Document = pdfViwer.PrintDocument;
                    dialog.PrinterSettings.PrinterName = PrinterName;
                    dialog.Document.Print();
                    pdfViwer.Dispose();

                    if (pdfViwer.IsDisposed)
                    {
                        return Json("true");
                    
                }
                else
                {
                    Logger.Log("Something went wrong");
                    return Json("false");
                }
        
                  


            }
            Logger.Log("Something went wrong");
            return Json("false");
        
            //Logger.Log(e.Message);
        }
            //catch (Exception e)
            //{
            //    Logger.Log(e.Message);
            //    return Json("false");
            //}
        //}

        [HttpGet]
        [Route("GetPrinters")]
        public List<Printer> GetPrinters()
        {
            List<Printer> printers = new List<Printer>();
            
            using (SqlCommand command = new SqlCommand("SELECT * FROM TextStation", ConnectionFactory.Instance.GetSqlConnection("Imported_WorkordersDB")))
            {
                var reader = command.ExecuteReader();

                while (reader.Read())
                {
                    printers.Add(new Printer() { 
                        Id = reader.GetInt32(0),
                        WhsCode = reader.GetString(1),
                        WhsName = reader.GetString(2),
                        PrinterName = reader.GetString(3)
                    });
                }
            }

            return printers;
        }

        public struct SlipItem
        {
            public string Code { get; set; }
            public string Description { get; set; }
            public string Qty { get; set; }
            public string UOM { get; set; }
        }
    }
}
