//using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Web.Mvc;
using ActionResult = System.Web.Mvc.ActionResult;
using EBSU_PRINT_API.Services;
using FromBodyAttribute = Microsoft.AspNetCore.Mvc.FromBodyAttribute;
using CrystalDecisions.CrystalReports.Engine;
using System.Drawing.Printing;
using System.Security.Principal;
using System.IO;
using EBSUStandardLibrary.Utilities;
using EBSU_PRINT_API.Models.Dto;
using EBSU_PRINT_API.Models;
using Newtonsoft.Json;

namespace EBSU_PRINT_API.Controllers
{
    //[Route("api/[controller]")]
    //[ApiController]
    public class PrintController : Controller
    {
        public static string BolTemplatePath = "\\\\web02\\resources.ebsu.ca\\BOL_fixed_fichiers\\BON_DE_LIVRAISON.rpt";
        public static string SqlAdd = "sql01";
        public static string SapDataBase = "EBSU2";
        public static string SqlUser = "sa";
        public static string SqlPwd = "zsw21qa!";

        //[HttpPost]
        //[Route("/PrintLabel")]
        public ActionResult PrintLabel([FromBody] string FileName, [FromBody] string PrinterName)
        {
            BTWPrintService.Print(FileName, PrinterName);

            return Json("Ok");
        }

        public ActionResult PrintBillOfLading( [FromBody] LivraisonWithWhLocation livraisonAndWh, [FromBody] Controller controller = null)
        {
            try
            {
                if(controller!=null) controller = this;
                return Json(RenderViewToString(controller.ControllerContext, "~/Views/Dock/printBillOfLading.cshtml", livraisonAndWh));
            }catch (Exception ex) { Logger.Log(ex.Message); return Json(""); }
        }

        private static string RenderViewToString(ControllerContext context, string viewName, object model)
        {
            //if (string.IsNullOrEmpty(viewName))
            //    viewName = context.RouteData.GetRequiredString("action");

            var viewData = new ViewDataDictionary(model);

            using (var sw = new StringWriter())
            {
                var viewResult = ViewEngines.Engines.FindPartialView(context, viewName);
                var viewContext = new ViewContext(context, viewResult.View, viewData, new TempDataDictionary(), sw);
                viewResult.View.Render(viewContext, sw);    

                return sw.GetStringBuilder().ToString();
            }   
        }







        public ActionResult PrintPacking([FromBody] int docEntry, [FromBody] string numatcard, [FromBody] string printer)
        {
            ReportDocument doc = GeneratePackingSlip(docEntry);

            PrinterSettings settings = new PrinterSettings()
            {
                MinimumPage = 1,
                MaximumPage = int.MaxValue,
                Collate = true,
                PrinterName = printer
            };
            using (WindowsImpersonationContext wic = WindowsIdentity.Impersonate(IntPtr.Zero))
            {
                doc.PrintToPrinter(settings, new PageSettings(settings), false);
                wic.Undo();

                doc.Close();
                doc.Dispose();
            }

            return Json("printing station not found");
        }

        private ReportDocument GeneratePackingSlip(int docEntry)
        {

            ReportDocument doc = new ReportDocument();
            doc.Load(BolTemplatePath);
            doc.DataSourceConnections[0].SetConnection(SqlAdd, SapDataBase, SqlUser, SqlPwd);
            doc.SetParameterValue("DocKey@", docEntry);

            return doc;
        }

        public struct LivraisonWithWhLocation
        {
            public string transRef { get; set; }
            public string refcp { get; set; }

            public string truckNumber { get; set; }
            public string seal { get; set; }
            public List<StoreDTO> stores { get; set; }
            public string appointment { get; set; }

            public vw_transporteurs transporter { get; set; }

            public string whAdress { get; set; }
            public string whCityAndPostalCode { get; set; }
        }

        public static T DeserializeJson<T>(string json)
        {
            JsonSerializer serializer = new JsonSerializer();

            using (StringReader stringReader = new StringReader(json))
            using (JsonReader jsonReader = new JsonTextReader(stringReader))
            {
                return serializer.Deserialize<T>(jsonReader);
            }
        }
    }
}