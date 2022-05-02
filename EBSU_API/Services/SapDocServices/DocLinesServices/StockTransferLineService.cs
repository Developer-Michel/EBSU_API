using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using EBSUStandardLibrary.MDL.DocModel;
using Microsoft.Extensions.Configuration;
using SAPbobsCOM;

namespace EBSU_API.Services.SapDocServices.SapDocLinesServices
{
    public class StockTransferLineService
    {
        private IConfigurationRoot appSettings { get; set; }
        private Wor4Service wor4Service;
        private ObinService obinService;

        private StockTransferLineService()
        {
            var configurationBuilder = new ConfigurationBuilder();
            var path = Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json");
            configurationBuilder.AddJsonFile(path, false);
            appSettings = configurationBuilder.Build();
            wor4Service = Wor4Service.Instance;
            obinService = ObinService.Instance;

        }

        public static StockTransferLineService Instance { get; } = new StockTransferLineService();




        internal void AddLine(StockTransfer doc, DocumentLineModel line)
        {

            doc.Lines.WarehouseCode = line.Warehouse;
            doc.Lines.FromWarehouseCode = line.FromWarehouseCode;
            doc.Lines.Quantity = line.Quantity;
            doc.Lines.ItemCode = line.ItemCode;
            if (line.UomEntry != null)
                doc.Lines.UoMEntry = Convert.ToInt32(line.UomEntry);
            doc.Lines.Add();

        }
        public void AddLinesToDocument(StockTransfer doc, List<DocumentLineModel> docLines)
        {
            doc.Lines.SetCurrentLine(0);
            Debug.Write(doc.Lines.Count);
            Debug.WriteLine(doc.Lines.ItemCode);

            if (doc.Lines.ItemCode != "")
            {
                doc.Lines.SetCurrentLine(doc.Lines.Count - 1);
                doc.Lines.Add();
            }


            foreach (var line in docLines)
            {
                AddLine(doc, line);
            }
        }

        public void UpdateLines(StockTransfer doc, List<DocumentLineModel> lines)
        {
            foreach (var line in lines)
            {

                UpdateLine(doc, line);
            }
        }
        public void UpdateLine(StockTransfer doc, DocumentLineModel line)//line must have visorder set
        {
            doc.Lines.SetCurrentLine(line.VisOrder);
            if (line.Warehouse != null)
                doc.Lines.WarehouseCode = line.Warehouse;
            if (line.Warehouse != null)
                doc.Lines.FromWarehouseCode = line.FromWarehouseCode;
           
            if (line.UomEntry != null)
                doc.Lines.UoMEntry = Convert.ToInt32(line.UomEntry);
            doc.Lines.Quantity = line.Quantity;
        }

        public void RemoveLinesOfDocument(StockTransfer doc, List<DocumentLineModel> lines)
        {
            foreach (var line in lines)
            {

                RemoveLine(doc, line);
            }
        }

        private void RemoveLine(StockTransfer doc, DocumentLineModel line)
        {
            doc.Lines.SetCurrentLine(line.VisOrder);
            doc.Lines.Delete();
        }
    }
}

