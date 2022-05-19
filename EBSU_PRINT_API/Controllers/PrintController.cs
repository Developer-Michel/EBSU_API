//using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Http;
using ActionResult = System.Web.Mvc.ActionResult;
using RouteAttribute = System.Web.Mvc.RouteAttribute;
using HttpPostAttribute = System.Web.Mvc.HttpPostAttribute;
using EBSU_PRINT_API.Services;
using FromBodyAttribute = Microsoft.AspNetCore.Mvc.FromBodyAttribute;
using CrystalDecisions.CrystalReports.Engine;
using System.Drawing.Printing;
using System.Security.Principal;
using EBSUStandardLibrary.MDL.Dto;
using EBSUStandardLibrary.MDL;
using System.IO;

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

        public string PrintBillOfLading([FromBody] Controller controller, [FromBody] LivraisonWithWhLocation livraisonAndWh)
        {
            return RenderViewToString(this.ControllerContext, "~/Views/Dock/printBillOfLading.cshtml", livraisonAndWh);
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
            public string transRef;
            public string refcp;

            public string truckNumber;
            public string seal;
            public List<StoreDTO> stores;
            public string appointment;

            public vw_transporteurs transporter;

            public string whAdress;
            public string whCityAndPostalCode;
        }
    }
}