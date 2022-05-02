using System;
using System.Collections.Generic;
using System.Threading;
using EBSU_API.Helpers;
using EBSUStandardLibrary.MDL;
using EBSUStandardLibrary.Utilities;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using Microsoft.Extensions.Configuration;
using SAPbobsCOM;

namespace EBSU_API.Services.SapDocServices
{
    public class PackageService
    {
        private IConfigurationRoot appSettings { get; set; }

        public PackageService()
        {

            appSettings = ConnectionFactory.Instance.appSettings;

        }

        public static PackageService Instance { get; } = new PackageService();


        public void AddPackagesToDocFromOriginDoc(Documents doc, Documents orignalDocuments)
        {
            int packageNum = 0;
            for (int i = 0; i < orignalDocuments.Lines.Count; i++)
            {
                orignalDocuments.Lines.SetCurrentLine(i);
                var pkgCount = orignalDocuments.Lines.PackageQuantity;
                var itemPerPkg = orignalDocuments.Lines.Quantity / orignalDocuments.Lines.PackageQuantity;
                if (itemPerPkg % 1 != 0)
                    throw new Exception("There is an error with the doc with docEntry: " + doc.DocEntry +
                                        "itemCode: " + orignalDocuments.Lines.ItemCode);

                for (int l = 0; l < pkgCount; l++)
                {
                    packageNum++;
                    doc.Packages.Number = packageNum;
                    doc.Packages.Type = "Pallet";
                    doc.Packages.UserFields.Fields.Item("U_ALL_Code").Value =
                        GeneratorHelper.GenerateUniqueRandomTenCharLongString();


                    doc.Packages.Items.ItemCode = orignalDocuments.Lines.ItemCode;
                    doc.Packages.Items.Quantity = itemPerPkg;
                    if (l < (orignalDocuments.Lines.PackageQuantity - 1)) //check if last so we dont create useless package line
                        doc.Packages.Add();
                }



            }
        }
    }
}
