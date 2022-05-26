using EBSUStandardLibrary.Utilities;
using Seagull.BarTender.Print;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;

namespace EBSU_PRINT_API.Services
{
    public class BTWPrintService
    {

        public static string Print(string fileName, string printerName)
        {
            Seagull.BarTender.Print.Messages msgs;
            LabelFormatDocument document;
            string step = "";
            Result result = new Result();

            try
            {
                step += "1";

                using (Engine btEngine = new Engine())
                {
                    btEngine.Start();
                    step += "2";

                    //string filePath = Path.Combine(System.IO.Directory.GetCurrentDirectory(), @"~\Content\Labels\" + LabelFileName);
                    if (File.Exists(fileName))
                    {
                        // Michel's version label = new LabelFormat(@"\\WEB02\resources.ebsu.ca\Labels\QR_PRINTER\" + LabelFileName);
                        document = btEngine.Documents.Open(fileName, printerName);
                        step += "3";

                        result = document.Print(fileName, out msgs);

                        btEngine.Stop(SaveOptions.DoNotSaveChanges, 10);
                        step += "4";
                        if (result == Result.Failure)
                            return result /*+ " " + step*/ + " : " + msgs[0].Text;
                        return result.ToString() /*+ " " + step*/;
                    }
                }
            }
            catch (Exception e)
            {
                msgs = null;
                Logger.Log(e.Message);
                return e.Message;
            }

            return "";
        }
    }
}