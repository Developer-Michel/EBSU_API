using EBSU_API.Helpers;
using EBSU_API.Services.SapDocServices.DocLinesServices.Interface;
using EBSU_API.Services.SapDocServices.Interface;
using EBSUStandardLibrary.MDL.SapModel;
using SAPbobsCOM;

namespace EBSU_API.Services.SapDocServices.DocLinesServices
{
    public class PackageService:IPackageService
    {

        public PackageService()
        {
            

        }



        //public void AddPackagesToDocFromOriginDoc(Documents doc, Documents orignalDocuments)
        //{
        //    int packageNum = 0;
        //    bool isLowes = orignalDocuments.CardCode == "C0000551";
        //    for (int i = 0; i < orignalDocuments.Lines.Count; i++)
        //    {
              
        //        orignalDocuments.Lines.SetCurrentLine(i);
        //        var pkgCount = orignalDocuments.Lines.PackageQuantity ; 
        //        var itemPerPkg = orignalDocuments.Lines.Quantity/orignalDocuments.Lines.PackageQuantity;
        //        if (itemPerPkg % 1 != 0)
        //            throw new Exception("There is an error with the doc with docEntry: " + doc.DocEntry +
        //                                "itemCode: " + orignalDocuments.Lines.ItemCode+" itemPerPkg is not Valid");

        //        for (int l = 0; l < pkgCount; l++)
        //        {
                    
        //            packageNum++;
        //            doc.Packages.Number = packageNum;
        //            doc.Packages.Type = "Pallet";
        //            if(isLowes)
        //                doc.Packages.UserFields.Fields.Item("U_ALL_Code").Value = GeneratorHelper.GenerateSSCCLowes().ToString();


        //            doc.Packages.Items.ItemCode = orignalDocuments.Lines.ItemCode;
        //            doc.Packages.Items.Quantity = itemPerPkg;
        //            doc.Packages.Add();
        //        }



        //    }
        //}

        public void AddPackagesToDraft(Documents orignalDocuments,Documents draftDoc, DocumentModel doc)
        {
            draftDoc.Packages.SetCurrentLine(draftDoc.Packages.Count - 1);
            int packageNum = draftDoc.Packages.Number;
            bool isLowes = orignalDocuments.CardCode == "C0000551";
            
            foreach (var pack in doc.Packages)
            {
                var i = draftDoc.Packages.Type;
                if (draftDoc.Packages.Type != "" && draftDoc.Packages.Type != null)//checked if current line already used
                    draftDoc.Packages.Add();
                packageNum++;
                draftDoc.Packages.Number = packageNum;
                draftDoc.Packages.Type = pack.PackageTyp;
                draftDoc.Packages.UserFields.Fields.Item("U_IWO_linkID").Value = pack.UIwoLinkId;
                if (isLowes)
                    draftDoc.Packages.UserFields.Fields.Item("U_ALL_Code").Value = GeneratorHelper.GenerateSSCCLowes().ToString();

                foreach(var item in pack.Items)
                {
                    draftDoc.Packages.Items.ItemCode = item.ItemCode;
                    draftDoc.Packages.Items.Quantity = Convert.ToInt32(item.Quantity);
                }

            }
        }
    }
}
