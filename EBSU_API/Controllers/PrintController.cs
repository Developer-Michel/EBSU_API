//using EBSU_API.Helpers;
//using EBSUStandardLibrary;
//using EBSUStandardLibrary.Models.SapModels;
//using EBSUStandardLibrary.Utilities.Helper;
//using Microsoft.AspNetCore.Mvc;
//using SAPbobsCOM;

//// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

//namespace EBSU_API.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class PrintController : ControllerBase
//    {
//        private string getOitmVmsQuery = "select OITM.ItemCode, OITM.ItmsGrpCod, OITM.ItemName, OITM.FrgnName, OITB.ItmsGrpNam, OITM.U_COLLECTION, OITM.U_STYLE, [EBSU2].[dbo].[@STYLE].Name, OITM.PicturName, OITM.U_val_caissons, BWidth1, BLength1, BHeight1, CASE WHEN OITM.U_label_format is not null THEN OITM.U_label_format ELSE OITB.U_label_format END as U_label_format"
//                                         + " from OITM"
//                                         + " left outer join OITB on OITM.ItmsGrpCod = OITB.ItmsGrpCod"
//                                         + " left outer join [EBSU2].[dbo].[@COLLECTION] on OITM.U_COLLECTION = [EBSU2].[dbo].[@COLLECTION].Code"
//                                         + " left outer join[EBSU2].[dbo].[@STYLE] on OITM.U_STYLE = [EBSU2].[dbo].[@STYLE].Code"
//                                         //+" where OITM.SellItem = \'Y\' and OITM.validFor = \'Y\'"
//                                         + " order by OITB.ItmsGrpNam";
//        private string getOitmVmQuery  = "select OITM.ItemCode, OITM.ItmsGrpCod, OITM.ItemName, OITM.FrgnName, OITB.ItmsGrpNam, OITM.U_COLLECTION, OITM.U_STYLE, [EBSU2].[dbo].[@STYLE].Name, OITM.PicturName, OITM.U_val_caissons, BWidth1, BLength1, BHeight1, CASE WHEN OITM.U_label_format is not null THEN OITM.U_label_format ELSE OITB.U_label_format END as U_label_format"
//                                         + " from OITM"
//                                         + " left outer join OITB on OITM.ItmsGrpCod = OITB.ItmsGrpCod"
//                                         + " left outer join [EBSU2].[dbo].[@COLLECTION] on OITM.U_COLLECTION = [EBSU2].[dbo].[@COLLECTION].Code"
//                                         + " left outer join[EBSU2].[dbo].[@STYLE] on OITM.U_STYLE = [EBSU2].[dbo].[@STYLE].Code"
//                                         + " where OITM.ItemCode = '{0}'"
//                                         + " order by OITB.ItmsGrpNam";

//        private static string caissonQuery = "select OITM.CodeBars, OITM.U_Coeur, OITM.U_Couleur, OITM.U_Modele, OITM.U_COLLECTION, OITM.ItemName, OITM.FrgnName, OITM.U_val_caissons, OITM.ItemCode, OITB.ItmsGrpNam, OITM.PicturName, OITM.U_STYLE, [EBSU2].[dbo].[@STYLE].Name"
//                        + " from OITM"
//                        + " left outer join OITB on OITM.ItmsGrpCod = OITB.ItmsGrpCod"
//                        + " left outer join [EBSU2].[dbo].[@COLLECTION] on OITM.U_COLLECTION = [EBSU2].[dbo].[@COLLECTION].Code"
//                        + " left outer join [EBSU2].[dbo].[@STYLE] on OITM.U_STYLE = [EBSU2].[dbo].[@STYLE].Code"
//                        + " left outer join [EBSU2].[dbo].[@COEUR] on OITM.U_Coeur = [EBSU2].[dbo].[@COEUR].Code"
//                        + " left outer join [EBSU2].[dbo].[@COULEUR] on OITM.U_Couleur = [EBSU2].[dbo].[@COEUR].Code"
//                        + " left outer join [EBSU2].[dbo].[@MODELE] on OITM.U_Modele = [EBSU2].[dbo].[@MODELE].Code";



//        // GET: api/<PrintController>
//        [HttpGet]
//        public IEnumerable<string> Get()
//        {
//            return new string[] { "value1", "value2" };
//        }

//        [HttpGet]
//        [Route("GetOitmVMs")]
//        public IActionResult GetOitmVMs()
//        {
//            using CustomCompany connectionCompany = ConnectionFactory.Instance.GetLooseCompany();
//            Company company = connectionCompany.company;

//            List<OitmVM> items = new List<OitmVM>();
//            SAPbobsCOM.Recordset Rset = (Recordset)company.GetBusinessObject(BoObjectTypes.BoRecordset);

//            Rset.DoQuery(getOitmVmsQuery);
//            while (!Rset.EoF)
//            {
//                items.Add(new OitmVM
//                {
//                    ItemCode = Rset.Fields.Item("ItemCode").Value.ToString(),
//                    GroupCode = Rset.Fields.Item("ItmsGrpCod").Value.ToString(),
//                    ItemName = Rset.Fields.Item("ItemName").Value.ToString(),
//                    ForeignName = Rset.Fields.Item("FrgnName").Value.ToString(),
//                    GroupName = Rset.Fields.Item("ItmsGrpNam").Value.ToString(),
//                    Collection = Rset.Fields.Item("U_COLLECTION").Value.ToString(),
//                    Style = Rset.Fields.Item("Name").Value.ToString(),
//                    ItemPicture = Rset.Fields.Item("PicturName").Value.ToString(),
//                    IsCaisson = (int.Parse(Rset.Fields.Item("U_val_caissons").Value.ToString()) != 0 ? true : false),
//                    Label = Rset.Fields.Item("U_label_format").Value.ToString().ToUpperInvariant(),
//                    Dimensions = new OITM_Dimension()
//                    {
//                        inchHeight = decimal.Parse(Rset.Fields.Item("BHeight1").Value.ToString()),
//                        inchLength = decimal.Parse(Rset.Fields.Item("BLength1").Value.ToString()),
//                        inchWidth = decimal.Parse(Rset.Fields.Item("BWidth1").Value.ToString()),
//                    }
//                });
//                Rset.MoveNext();
//            }
//            return Ok(WebHelper.Instance.SerializeObject(items));
//        }

//        [HttpGet]
//        [Route("GetOitmVM/{itemCode}")]
//        public IActionResult GetOitmVM(string itemCode)
//        {
//            itemCode = itemCode.ToUpperInvariant();
//            OitmVM item = null;

//            using CustomCompany connectionCompany = ConnectionFactory.Instance.GetLooseCompany();
//            SAPbobsCOM.Recordset Rset = (Recordset)connectionCompany.company.GetBusinessObject(BoObjectTypes.BoRecordset);

//            Rset.DoQuery(string.Format(getOitmVmQuery, itemCode));
//            item = new OitmVM
//            {
//                ItemCode = Rset.Fields.Item("ItemCode").Value.ToString(),
//                GroupCode = Rset.Fields.Item("ItmsGrpCod").Value.ToString(),
//                ItemName = Rset.Fields.Item("ItemName").Value.ToString(),
//                ForeignName = Rset.Fields.Item("FrgnName").Value.ToString(),
//                GroupName = Rset.Fields.Item("ItmsGrpNam").Value.ToString(),
//                Collection = Rset.Fields.Item("U_COLLECTION").Value.ToString(),
//                Style = Rset.Fields.Item("Name").Value.ToString(),
//                ItemPicture = Rset.Fields.Item("PicturName").Value.ToString(),
//                IsCaisson = (int.Parse(Rset.Fields.Item("U_val_caissons").Value.ToString()) != 0 ? true : false),
//                Label = Rset.Fields.Item("U_label_format").Value.ToString().ToUpperInvariant(),
//                Dimensions = new OITM_Dimension()
//                {
//                    inchHeight = decimal.Parse(Rset.Fields.Item("BHeight1").Value.ToString()),
//                    inchLength = decimal.Parse(Rset.Fields.Item("BLength1").Value.ToString()),
//                    inchWidth = decimal.Parse(Rset.Fields.Item("BWidth1").Value.ToString()),
//                }
//            };
//            return Ok(WebHelper.Instance.SerializeObject(item));
//        }

//        [HttpGet]
//        [Route("GetCaisson/{itemCode}/{quantity}")]
//        public IActionResult GetCaisson(string itemCode, int quantity)
//        {
//            Caisson caisson;

//            using CustomCompany connectionCompany = ConnectionFactory.Instance.GetLooseCompany();
//            SAPbobsCOM.Recordset Rset = (Recordset)connectionCompany.company.GetBusinessObject(BoObjectTypes.BoRecordset);


//            Rset.DoQuery(caissonQuery + $" where OITM.ItemCode = \'{itemCode}\'");

//            caisson = new Caisson()
//            {
//                barPiece = Rset.Fields.Item("CodeBars").Value.ToString(),
//                cardName = "",
//                codebar = Rset.Fields.Item("CodeBars").Value.ToString(),
//                coeur = Rset.Fields.Item("U_Coeur").Value.ToString(),
//                couleur = Rset.Fields.Item("U_Couleur").Value.ToString(),
//                modele = Rset.Fields.Item("U_Modele").Value.ToString(),
//                collection = Rset.Fields.Item("U_COLLECTION").Value.ToString(),
//                custom = false,
//                customSKU = "",
//                dimension = "",
//                itemName = Rset.Fields.Item("ItemName").Value.ToString(),
//                foreignName = Rset.Fields.Item("FrgnName").Value.ToString(),
//                isCaisson = (int.Parse(Rset.Fields.Item("U_val_caissons").Value.ToString()) != 0 ? true : false),
//                itemCode = itemCode,
//                itemGroup = Rset.Fields.Item("ItmsGrpNam").Value.ToString(),
//                linkID = "",
//                lineNum = "",
//                num = "",
//                numAtCard = "",
//                picture = Rset.Fields.Item("PicturName").Value.ToString(),
//                picture2 = Rset.Fields.Item("PicturName").Value.ToString(),
//                piece = "",
//                quantite = quantity.ToString(),
//                style = Rset.Fields.Item("Name").Value.ToString(),

//            };
//            return Ok(WebHelper.Instance.SerializeObject(caisson));
//        }

//        // Added by Michel for 

//        [HttpGet]
//        [Route("GetCaissonForInventory/{itemCode}/{quantity}/{itemQty}/{uomName}/{comment}/{userName}")]
//        public IActionResult GetCaissonForInventory(string itemCode, int quantity,int itemQty,string uomName,string comment,string userName)
//        {
//            Caisson caisson;
//            Oitm item = OitmService.Instance.GetOitm(itemCode);
//            var dimension = $"W: {item.UEbsuMfgLargeurMm} L: {item.UEbsuMfgHauteurMm} H: {item.UEbsuMfgEpaisseurMm}";
//            dimension = dimension.Replace(",", ".");
//            caisson = new Caisson()
//            {
//                barPiece = item.CodeBars,
//                cardName = item.CardCode,
//                codebar = item.CodeBars,
//                coeur = item.UCoeur,
//                couleur = item.UCouleur,
//                modele = item.UModele,
//                collection = item.UCollection,
//                custom = false,
//                itemUOM = item.CntUnitMsr,
//                customSKU = "",
//                dimension = dimension,
//                itemName = item.ItemName,
//                foreignName = item.FrgnName,
//                isCaisson = item.UValCaissons != 0,
//                itemCode = itemCode,
//                itemGroup = item.ItmsGrpCod.ToString(),
//                linkID = "",
//                lineNum = "",
//                num = "",
//                numAtCard = "",
//                picture = item.PicturName,
//                picture2 = item.UPicturName,
//                piece = "",
//                quantite = quantity.ToString(),
//                style = ""
//            };
//            return Ok(WebHelper.Instance.SerializeObject(caisson));

//        }

//        //public IActionResult GetCaissonsFromWorkOrder(string itemCode, int docEntry,string comment, string userName)
//        //{
//        //    using SapContext context = new SapContext();
//        //    Caisson caisson = new Caisson();
//        //    Oitm item = OitmService.Instance.GetOitm(itemCode);
//        //    var owor = OworService.Instance.GetDoc(docEntry);
//        //    var wor4 = context.Wor4.Where()
//        //    var dimension = $"W: {item.UEbsuMfgLargeurMm} L: {item.UEbsuMfgHauteurMm} H: {item.UEbsuMfgEpaisseurMm}";
//        //    dimension = dimension.Replace(",", ".");
//        //    caisson = new Caisson()
//        //    {
//        //        barPiece = item.CodeBars,
//        //        cardName = item.CardCode,
//        //        codebar = item.CodeBars,
//        //        coeur = item.UCoeur,
//        //        couleur = item.UCouleur,
//        //        modele = item.UModele,
//        //        collection = item.UCollection,
//        //        custom = false,
//        //        customSKU = "",
//        //        dimension = dimension,
//        //        itemName = item.ItemName,
//        //        foreignName = item.FrgnName,
//        //        isCaisson = item.UValCaissons != 0,
//        //        itemCode = itemCode,
//        //        itemGroup = item.ItmsGrpCod.ToString(),
//        //        linkID = "",
//        //        lineNum = "",
//        //        num = "",
//        //        numAtCard = "",
//        //        picture = item.PicturName,
//        //        picture2 = item.UPicturName,
//        //        piece = "",
//        //        quantite = "1",
//        //        style = "",
//        //        itemUOM = "unité",
//        //        comment = "OworDocNum: "+ owor.DocumentNumber,
//        //        userName = userName
//        //    };
//        //    return Ok(WebHelper.Instance.SerializeObject(caisson));
//        //}

//        /*
//		Utiliser BarTender version 10.1.4.1 
//		Path:
//		\\Web01\c$\Program Files(x86)\Seagull\BarTender Suite\SDK\Assemblies\Seagull.BarTender.Print.dll
//		*/

//    }
//}
