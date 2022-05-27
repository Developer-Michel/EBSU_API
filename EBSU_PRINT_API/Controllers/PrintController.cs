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
using System.Net.Http;
using EBSUStandardLibrary.Utilities;
using EBSU_PRINT_API.Models.Dto;
using EBSU_PRINT_API.Models;
using Newtonsoft.Json;
using EBSUStandardLibrary.MDL;

namespace EBSU_PRINT_API.Controllers
{
    public class PrinterDTO
    {
        public string FileName {get;set;}
        public string PrinterName { get; set; }


    }
    //[Route("api/[controller]")]
    //[ApiController]
    public class PrintController : Controller
    {
        public static string BolTemplatePath = "\\\\web02\\resources.ebsu.ca\\BOL_fixed_fichiers\\BON_DE_LIVRAISON.rpt";
        public static string SqlAdd = "sql01";
        public static string SapDataBase = "EBSU2";
        public static string SqlUser = "sa";
        public static string SqlPwd = "zsw21qa!";

        public PrintController()
        {

        }
  
        //[HttpPost]
        //[Route("/PrintLabel")]
        public ActionResult PrintLabel([FromBody] UniversalDto<PrinterDTO> data)
        {
            var dto = data.Object;
            BTWPrintService.Print(dto.FileName, dto.PrinterName);

            return Json("Ok");
        }

        public ActionResult PrintBillOfLading( LivraisonWithWhLocation livraisonAndWh, [FromBody] Controller controller)
        {
            //return Json("test", JsonRequestBehavior.AllowGet);
            try
            {
                if (controller == null) controller = this;
                var result = RenderViewToString(controller.ControllerContext, "~/Views/Dock/printBillOfLading.cshtml", livraisonAndWh);
                return Json(result);
            }
            catch (Exception ex)
            {
                Logger.Log(ex.Message); return Json(ex.Message);
            }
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

    public class LivraisonWithWhLocation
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
        public LivraisonWithWhLocation(string transRef, string refcp, string truckNumber, string seal, List<StoreDTO> stores, string appointment, vw_transporteurs transporter, string whAdress, string whCityAndPostalCode)
        {
            this.transRef = transRef;
            this.refcp = refcp;
            this.truckNumber = truckNumber;
            this.seal = seal;
            this.stores = stores;
            this.appointment = appointment;
            this.transporter = transporter;
            this.whAdress = whAdress;
            this.whCityAndPostalCode = whCityAndPostalCode;
        }
        [JsonConstructor]
        public LivraisonWithWhLocation() { }
    }

}