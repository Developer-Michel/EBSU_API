
//using EBSU_API.Helpers;
//using EBSUStandardLibrary;
//using EBSUStandardLibrary.AchatAutmatiseDML;
//using EBSUStandardLibrary.AchatAutmatiseMDL;
//using EBSUStandardLibrary.Utilities;
//using Microsoft.Extensions.Configuration;
//using SAPbobsCOM;
//using System;
//using System.Collections.Generic;
//using System.Data;
//using System.Data.SqlClient;
//using System.IO;
//using System.Linq;
//using System.Text.RegularExpressions;
//using System.Threading.Tasks;
//using System.Text.Json;
//using System.Text.Json.Serialization;
//using System.Web;
//using System.Text;
//using EBSU_API.Services.Interface;
//using Microsoft.AspNetCore.Connections;
//using Microsoft.Data.SqlClient;

//namespace EBSU_API.Services
//{
//    //Ce service est utilisé pour l'application EBSUAchatAutomatise
//    public class AchatAutomatiseService:IAchatAutomatiseService
//    {
//        public AchatAutomatiseService(IConfiguration appSettings, ConnectionFactory connectionFactory)
//        {
//            _appSettings = appSettings;
//            _connectionFactory = connectionFactory;
//        }

//        private IConfiguration _appSettings;
//        private readonly ConnectionFactory _connectionFactory;
//        private bool isStarted = false;

//        //Liste gérer par la SQLDAO
//        private const string SelectInventaireMatierePremier = "SELECT * FROM f_Tbl_inv_matiere_premiere() where QtyCommande <> 0 or QtyAchat <> 0";
//        private const string sp_ExtractBomPerPuchaseOrder = "p_extract_bom_per_purchase_order";
//        //private const string SelectAllOnglet = "Select * from [Onglet]";
//        private const string SelectCategories = "select * from [GroupeItem]";
//        private const string InsertNewOnglet = "UPDATE [Onglet] SET Id=@Id, Description = @Description";
//        private const string SelectWarehouses = "SELECT * from [OWHS] where Inactive = 'N'";
//        private const string SelectTRPMethod = "Select * From [OSHP]";
//        private const string SelectPaymentMethod = "select * From [OCTG]";
//        //private const string SelectDevises = "Select * From [OCRN]";
//        //private const string SelectLanguage = "Select * From [OLNG]";
//        //private const string SelectCardcode = "select CardCode from [OCRD] where CardName=@CardName";
//        //private const string Get_SAP_Last_Purchase = @"Select [f_Get_Sap_Last_Purchase_Price](@CardCode,@ItemCode) AS LastPurchasePrice";

//        //private const string insertPoHeader = "INSERT INTO [OPOR](CardCode, DocDate, DocDueDate, NumAtCard, " +
//        //                                 "DocCur, TrnspCode, Series, StreetS, StreetNoS, BlockS, CityS, ZipCodeS, CountyS, StateS, CountryS, BuildingS, GroupNum" +
//        //                                  ") VALUES(@CardCode, @DocDate, @DocDueDate, @NumAtCard, @DocCur, @TrnspCode, @Series, @StreetS, @StreetNoS, @BlockS," +
//        //                                  " @CityS, @ZipCodeS, @CountyS, @StateS, @CountryS, @BuildingS, @GroupNum" +
//        //                                  ")";

//        //private const string insertPoDetail = "INSERT INTO [POR1](" +
//        //                                      "DocNum,Sequence, ItemCode, UnitPrice, Warehouse, Quantity, ShipDate, UomEntry,LineTotal,NumAtCard) VALUES(" +
//        //                                      "@DocNum,@Sequence, @ItemCode, @UnitPrice, @Warehouse, @Quantity, @ShipDate, @UomEntry, @LineTotal,@NumAtCard" +
//        //                                      ")";
//        ////private const string insertPoHeader = "INSERT INTO [Transaction_PO_Header](CardCode, DocDate, DocDueDate, NumAtCard, " +
//        //                                      "DocCur, TrnspCode, Series, StreetS, StreetNoS, BlockS, CityS, ZipCodeS, CountyS, StateS, CountryS, BuildingS, GroupNum" +
//        //                                       ") VALUES(@CardCode, @DocDate, @DocDueDate, @NumAtCard, @DocCur, @TrnspCode, @Series, @StreetS, @StreetNoS, @BlockS," +
//        //                                       " @CityS, @ZipCodeS, @CountyS, @StateS, @CountryS, @BuildingS, @GroupNum" +
//        //                                       ")";
//        //private const string insertPoDetail = "INSERT INTO [Transaction_PO_Detail](" +
//        //    "TrxNum,Sequence, ItemCode, UnitPrice, Warehouse, Quantity, ShipDate, UomEntry,LineTotal,NumAtCard) VALUES(" +
//        //    "@TrxNum,@Sequence, @ItemCode, @UnitPrice, @Warehouse, @Quantity, @ShipDate, @UomEntry, @LineTotal,@NumAtCard" +
//        //    ")";

//        //  private const string SelectReferenceNumber = "Select  TOP 1 NumAtCard FROM EBSU2.dbo.ordr  ORDER BY NumAtCard DESC";
//        private const string SelectReferenceNumber = "Select  TOP 1 NumAtCard FROM [OPOR]  ORDER BY NumAtCard DESC";





//        //private const string SelectOPORDocNum = "select DocNum from [OPOR] where NumAtCard=@NumAtCard";


//        //private const string updatePoDetail = "UPDATE [Transaction_PO_Detail] SET " +
//        //    " TrxNum=@TrxNum, Sequence=@Sequence, ItemCode=@ItemCode, UnitPrice=@UnitPrice, Warehouse=@Warehouse, Quantity=@Quantity, ShipDate=@ShipDate, UomEntry=@UomEntry, LineTotal=@LineTotal" +
//        //    "WHERE TrxNum=@TrxNum AND ItemCode=@ItemCode";
//        //private const string updatePoHeader = "UPDATE [Transaction_PO_Header] SET " +
//        //  "TrxNum=@TrxNum, CardCode=@CardCode, DocDate=@DocDate, DocDueDate=@DocDueDate, NumAtCard=@NumAtCard, DocCur=@DocCur, TrnspCode=@TrnspCode, Series=@Series, StreetS=@StreetS, StreetNoS=@StreetNoS, BlockS=@BlockS, CityS=@CityS, ZipCodeS=@ZipCodeS, CountyS=@CountyS, StateS=@StateS, CountryS=@CountryS, BuildingS=@BuildingS, GroupNum=@GroupNum " +
//        //  "WHERE TrxNum=@TrxNum";





//        /*  public bool AjouterUnOnglet(string Description)
//         {
//             if (!Description.Equals("") || !Description.Equals(null))
//             {
//                 Onglets.Add(new Onglet { Description = Description });
//                 return true;
//             }
//             return false;
//         }*/
//        //Peut être appellée plusieurs fois.
//        public void InsertNouveauOngletToSQL(Onglet onglet)
//        {
            

//            //if (VerifierSiOngletExiste(onglet) == null)
//            //{
//            //    using (SqlConnection connection = new SqlConnection(connectionStringDev))
//            //    {
//            //        connection.Open();
//            SqlCommand command = new SqlCommand(InsertNewOnglet, _connectionFactory.GetSqlConnection("DeveloppementDB"));

//            command.Parameters.AddWithValue("@Description", onglet.Description);

//            command.ExecuteNonQuery();
//            //    }

//            //}

//        }

//        public async void InsertNouveauOngletToJSON(string ongletName)
//        {
//            var oldOnglets = RetournerListeOnglets();

//            var newOnglet = new Onglet();
//            newOnglet.Id = oldOnglets.Last().Id++;
//            newOnglet.Description = ongletName;
//            newOnglet.Groupes = Array.Empty<Categorie>();
//            newOnglet.NomGroupe = Array.Empty<string>();

//            oldOnglets.Add(newOnglet);

//            await using FileStream createStream = File.Create(_appSettings["AchatAutomatiserOngletsFilePath"]);
//            await JsonSerializer.SerializeAsync(createStream, oldOnglets);
//        }


//        public async Task SaveOngletsListAsync(List<Onglet> onglets)
//        {
//            await using FileStream createStream = File.Create(_appSettings["AchatAutomatiserOngletsFilePath"]);
//            await JsonSerializer.SerializeAsync(createStream, onglets);
//        }


//        //public bool CreatePO()
//        //{
//        //    throw new NotImplementedException();
//        //}

//        public bool InsertPO(Company EBSU, Transaction_PO_Header tph)
//        {
//            var reference = "";
//            bool result = false;
//            var DocNum = -1;
//            reference = SetPoReferenceNumberToSendToDatabase(EBSU, tph.Reference);
//            if (InsertPoHeader(EBSU, tph, reference))

//                DocNum = GetPurchaseOrderDocEntryNumberByReferenceNumber(EBSU, reference);

//            if (DocNum > 0)
//            {
//                foreach (Transaction_PO_Detail d in tph.Details)
//                {
//                    d.Reference = reference;
//                    d.DocNum = DocNum;

//                    if (InsertPoDetail(EBSU, d))
//                        result = true;
//                    else
//                    {
//                        result = false;
//                        break;
//                    }
//                }
//            }
//            return result;
//        }

//        //public bool UpdatePO()
//        //{
//        //    throw new NotImplementedException();
//        //}
//        public int GetPurchaseOrderDocEntryNumberByReferenceNumber(Company EBSU, string NumAtCard)
//        {
//            string SelectOPORDocNum = $"select DocNum from [OPOR] where NumAtCard=\'{NumAtCard}\'";

//            SAPbobsCOM.Recordset Rset = (Recordset)EBSU.GetBusinessObject(BoObjectTypes.BoRecordset);
//            Rset.DoQuery(SelectOPORDocNum);

//            return int.Parse(Rset.Fields.Item("DocNum").ToString());

//            //var DocNum = 0;
//            //using (SqlConnection connection = new SqlConnection(
//            //         $"Server={_appSettings["SAPServer"]}; Database={_appSettings["SAPDatabase"]}; " +
//            //         $"User Id={_appSettings["SQLUser"]}; Password={_appSettings["SQLPassword"]}; Trusted_Connection=False;"))
//            //{
//            //    connection.Open();
//            //    SqlCommand command = new SqlCommand(SelectOPORDocNum, connection);
//            //    command.Parameters.Add(new SqlParameter("@NumAtCard", NumAtCard));

//            //    SqlDataReader reader = command.ExecuteReader();
//            //    if (reader.Read())
//            //    {
//            //        DocNum = reader.GetInt32(0);
//            //    }

//            //}

//            //return DocNum;
//        }
//        public bool InsertPoHeader(Company EBSU, Transaction_PO_Header tph, string reference)
//        {
//            InsertPoInfo(EBSU, tph);

//            //using (SqlConnection connection = new SqlConnection(
//            //        $"Server={_appSettings["SAPServer"]}; Database={_appSettings["SAPDatabase"]}; " +
//            //        $"User Id={_appSettings["SQLUser"]}; Password={_appSettings["SQLPassword"]}; Trusted_Connection=False;"))
//            //{
//            //    connection.Open();
//            //    SqlCommand command = new SqlCommand(insertPoHeader, connection);

//            //    //command.Parameters.Add("TrxNum",SqlDbType.Int).Value= tph.TrxNum;
//            //    if (GetCardCodeByCardName(tph.Details.FirstOrDefault().CardName) == null)
//            //    {
//            //        command.Parameters.Add("CardCode", SqlDbType.NVarChar).Value = DBNull.Value;
//            //    }
//            //    else command.Parameters.Add("CardCode", SqlDbType.NVarChar).Value = GetCardCodeByCardName(tph.Details.FirstOrDefault().CardName);

//            //    command.Parameters.Add("DocDate", SqlDbType.DateTime).Value = tph.DocDate;

//            //    command.Parameters.Add("DocDueDate", SqlDbType.DateTime).Value = tph.DocDueDate;

//            //    if (tph.Reference == null)
//            //    {

//            //        command.Parameters.Add("NumAtCard", SqlDbType.NVarChar).Value = DBNull.Value;
//            //    }
//            //    else
//            //        command.Parameters.Add("NumAtCard", SqlDbType.NVarChar).Value = reference;//Besoin d'une méthode pour aller récupérer le numéro de référence

//            //    if (tph.Currency.CurrencyCode == null)
//            //    {
//            //        command.Parameters.Add("DocCur", SqlDbType.NVarChar).Value = DBNull.Value;

//            //    }
//            //    else command.Parameters.Add("DocCur", SqlDbType.NVarChar).Value = tph.Currency.CurrencyCode;

//            //    command.Parameters.Add("TrnspCode", SqlDbType.SmallInt).Value = tph.transportMethod.TransportCode;

//            //    if (tph.Series != 0)
//            //    {
//            //        command.Parameters.Add("Series", SqlDbType.Int).Value = tph.Series;
//            //    }
//            //    else command.Parameters.Add("Series", SqlDbType.Int).Value = 0;
//            //    // Pour l'instant le numéro de série restera null
//            //    if (tph.address.Street == null)
//            //    {
//            //        command.Parameters.Add("StreetS", SqlDbType.NVarChar).Value = DBNull.Value;
//            //    }
//            //    else command.Parameters.Add("StreetS", SqlDbType.NVarChar).Value = tph.address.Street;


//            //    if (tph.address.StreetNo == null)
//            //    {
//            //        command.Parameters.Add("StreetNoS", SqlDbType.NVarChar).Value = DBNull.Value;
//            //    }
//            //    else command.Parameters.Add("StreetNoS", SqlDbType.NVarChar).Value = tph.address.StreetNo;

//            //    if (tph.address.Block == null)
//            //    {
//            //        command.Parameters.Add("BlockS", SqlDbType.NVarChar).Value = DBNull.Value;
//            //    }
//            //    else command.Parameters.Add("BlockS", SqlDbType.NVarChar).Value = tph.address.Block;

//            //    if (tph.address.City == null)
//            //    {
//            //        command.Parameters.Add("CityS", SqlDbType.NVarChar).Value = DBNull.Value;
//            //    }
//            //    else command.Parameters.Add("CityS", SqlDbType.NVarChar).Value = tph.address.City;
//            //    if (tph.address.ZipCode == null) { command.Parameters.Add("ZipCodeS", SqlDbType.NVarChar).Value = DBNull.Value; }
//            //    else command.Parameters.Add("ZipCodeS", SqlDbType.NVarChar).Value = tph.address.ZipCode;

//            //    if (tph.address.County == null)
//            //    {
//            //        command.Parameters.Add("CountyS", SqlDbType.NVarChar).Value = DBNull.Value;
//            //    }
//            //    else command.Parameters.Add("CountyS", SqlDbType.NVarChar).Value = tph.address.County;

//            //    if (tph.address.State == null)
//            //    {
//            //        command.Parameters.Add("StateS", SqlDbType.NVarChar).Value = DBNull.Value;
//            //    }
//            //    else command.Parameters.Add("StateS", SqlDbType.NVarChar).Value = tph.address.State;

//            //    if (tph.address.Country == null)
//            //    {
//            //        command.Parameters.Add("CountryS", SqlDbType.NVarChar).Value = DBNull.Value;
//            //    }
//            //    else command.Parameters.Add("CountryS", SqlDbType.NVarChar).Value = tph.address.Country;


//            //    if (tph.address.Building == null)
//            //    {
//            //        command.Parameters.Add("BuildingS", SqlDbType.NText).Value = DBNull.Value;
//            //    }
//            //    else command.Parameters.Add("BuildingS", SqlDbType.NText).Value = tph.address.Building;



//            //    command.Parameters.Add("GroupNum", SqlDbType.Int).Value = tph.GroupNum;





//            //    //recupere le num

//            //    //envoie a sap

//            //    int numRows = command.ExecuteNonQuery();

//            //    if (numRows > 0) return true;
//            //}
//            return false;
//        }



//        public bool InsertPoInfo(Company EBSU, Transaction_PO_Header tph)
//        {
//            if (EBSU.Connected)
//            {
//                Console.WriteLine("Connection Succeed !");
//            }
//            SAPbobsCOM.Documents PuchaseOrder = (Documents)EBSU.GetBusinessObject(BoObjectTypes.oPurchaseOrders);

//            //command.Parameters.Add("TrxNum",SqlDbType.Int).Value= tph.TrxNum;
//            PuchaseOrder.CardName = GetCardCodeByCardName(EBSU, tph.Details.FirstOrDefault().CardName);
//            PuchaseOrder.DocDate = tph.DocDate;
//            PuchaseOrder.DocDueDate = tph.DocDueDate;
//            PuchaseOrder.NumAtCard = SetPoReferenceNumberToSendToDatabase(EBSU, tph.Reference);//Besoin d'une méthode pour aller récupérer le numéro de référence
//            PuchaseOrder.DocCurrency = tph.Currency.CurrencyCode;

//            PuchaseOrder.TransportationCode = tph.transportMethod.TransportCode;

//            if (tph.Series != 0)
//            {

//                PuchaseOrder.Series = tph.Series;
//            }
//            else PuchaseOrder.Series = 0;
//            // Pour l'instant le numéro de série restera null
//            if (tph.address == null)
//            {
//                PuchaseOrder.Address = null;
//            }
//            else PuchaseOrder.Address = tph.address.StreetNo + ", " + tph.address.Street + " " + tph.address.City + " " + tph.address.ZipCode + " " + tph.address.Country;


//            //  PuchaseOrder.GroupNumber = tph.GroupNum;

//            int res = PuchaseOrder.Add();
//            //Add the PO Detail

//            foreach (Transaction_PO_Detail d in tph.Details)
//            {
//                if (d != null)
//                {
//                    InsertPoDetail(EBSU, d);
//                }

//            }


//            if (res != 0)
//            {
//                //ConnectionFactory.Instance.GetSapCompany().Disconnect();
//                return false;

//            }

//            return true;


//        }
//        //Add detail straight to SAP Business One

//        public async Task<IList<Categorie>> RetournerListeCategorie(Company EBSU)
//        {
//            List<Categorie> list = new List<Categorie>();
//            int id = 0;
//            try
//            {
//                SAPbobsCOM.Recordset Rset = (Recordset)EBSU.GetBusinessObject(BoObjectTypes.BoRecordset);

//                Rset.DoQuery("select ItmsGrpCod, ItmsGrpNam from OITB");
//                Rset.MoveFirst();
//                for (int i = 0; i < Rset.RecordCount; i++)
//                {
//                    list.Add(
//                        new Categorie
//                        {
//                            Id = id++,
//                            GroupeCode = Convert.ToInt16(Rset.Fields.Item("ItmsGrpCod").Value),
//                            GroupeName = Rset.Fields.Item("ItmsGrpNam").Value.ToString(),
//                            OngletId = -1
//                        });
//                    Rset.MoveNext();
//                }
//            }
//            catch (Exception ex)
//            {
//                Logger.Log(ex.Message);
//            }

//            return list;
//        }
//        public bool InsertPoDetail(Company EBSU, Transaction_PO_Detail tpd)
//        {

//            SAPbobsCOM.Document_Lines PODetail = (Document_Lines)EBSU.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oPurchaseOrders);

//            PODetail.ItemCode = tpd.ItemCode;
//            PODetail.Price = tpd.PurchasePrice;
//            PODetail.WarehouseCode = tpd.WhsCode;
//            PODetail.Quantity = tpd.QtyAchat;
//            PODetail.ShipDate = tpd.ShipDate;
//            // PODetail.UnitsOfMeasurment= tpd.UomEntry;
//            PODetail.LineTotal = tpd.LineTotal;

//            PODetail.Add();
//            return false;
//        }
//        //Update a transaction.
//        public bool UpdatePoHeader(Company EBSU, Transaction_PO_Header tph)
//        {
//            try
//            {
//                SAPbobsCOM.Documents PoHeader = (Documents)EBSU.GetBusinessObject(BoObjectTypes.oPurchaseOrders);
//                PoHeader.GetByKey(tph.TrxNum);

//                PoHeader.CardName = tph.Details.FirstOrDefault().CardName;
//                PoHeader.DocDate = tph.DocDate;
//                PoHeader.DocDueDate = tph.DocDueDate;
//                PoHeader.DocCurrency = tph.Currency.CurrencyCode;
//                PoHeader.TransportationCode = tph.transportMethod.TransportCode;
//                PoHeader.Address = tph.address.StreetNo + ", " + tph.address.Street + " " + tph.address.City + " " + tph.address.ZipCode + " " + tph.address.Country;
//                PoHeader.GroupNumber = tph.GroupNum;

//                PoHeader.Update();

//                //if (ConnectionFactory.Instance.GetSapCompany().GetLastErrorCode() != 0)
//                //Logger.Log(ConnectionFactory.Instance.GetSapCompany().GetLastErrorDescription());
//                //else
//                //    return true;
//            }
//            catch (Exception ex)
//            {
//                //Logger.Log(ex.Message);
//                return false;
//            }

//            //using (SqlConnection connection = new SqlConnection(
//            //        $"Server={_appSettings["SAPServer"]}; Database={_appSettings["SAPDatabase"]}; " +
//            //        $"User Id={_appSettings["SQLUser"]}; Password={_appSettings["SQLPassword"]}; Trusted_Connection=False;"))
//            //{
//            //    connection.Open();
//            //    SqlCommand command = new SqlCommand(updatePoHeader, connection);

//            //    command.Parameters.AddWithValue("@TrxNum", tph.TrxNum);
//            //    command.Parameters.AddWithValue("@CardCode", GetCardCodeByCardName(tph.Details.FirstOrDefault().CardName));
//            //    command.Parameters.AddWithValue("@DocDate", tph.DocDate);
//            //    command.Parameters.AddWithValue("@DocDueDate", tph.DocDueDate);
//            //    command.Parameters.AddWithValue("@NumAtCard", /*tph.NumAtCard*/"10145263");//Une méthode pour gérer le numéro po
//            //    command.Parameters.AddWithValue("@DocCur", tph.Currency.CurrencyCode);
//            //    command.Parameters.AddWithValue("@TrnspCode", tph.transportMethod.TransportCode);//une méthode pour gérer le code de transport
//            //    command.Parameters.AddWithValue("@Series", 0);
//            //    command.Parameters.AddWithValue("@StreetS", tph.address.Street);
//            //    command.Parameters.AddWithValue("@StreetNoS", tph.address.StreetNo);
//            //    command.Parameters.AddWithValue("@BlockS", tph.address.Block);
//            //    command.Parameters.AddWithValue("@CityS", tph.address.City);
//            //    command.Parameters.AddWithValue("@ZipCodeS", tph.address.ZipCode);
//            //    command.Parameters.AddWithValue("@CountyS", tph.address.County);
//            //    command.Parameters.AddWithValue("@StateS", tph.address.State);
//            //    command.Parameters.AddWithValue("@CountryS", tph.address.Country);
//            //    command.Parameters.AddWithValue("@BuildingS", tph.address.Building);
//            //    command.Parameters.AddWithValue("@GroupNum", tph.GroupNum);

//            //    int numRows = command.ExecuteNonQuery();

//            //    if (numRows > 0) return true;
//            //}
//            return false;
//        }

//        public bool UpdatePoDetail(Company EBSU, Transaction_PO_Detail tpd)
//        {
//            try
//            {
//                SAPbobsCOM.Recordset Rset = (Recordset)EBSU.GetBusinessObject(BoObjectTypes.BoRecordset);
//                Rset.DoQuery($"Select * FROM [POR1] WHERE DocEntry = \'{tpd.TrxNum}\' and ItemCode = \'{tpd.ItemCode}\'");

//                SAPbobsCOM.Documents PoDetail = (Documents)EBSU.GetBusinessObject(BoObjectTypes.oPurchaseOrders);

//                PoDetail.GetByKey(tpd.TrxNum);
//                PoDetail.Lines.SetCurrentLine(int.Parse(Rset.Fields.Item("LineNum").ToString()));

//                PoDetail.Lines.WarehouseCode = tpd.WhsCode;
//                PoDetail.Lines.UnitPrice = tpd.PurchasePrice;
//                PoDetail.Lines.Quantity = tpd.QtyAchat;

//                PoDetail.Update();

//                //if (ConnectionFactory.Instance.GetSapCompany().GetLastErrorCode() != 0)
//                //Logger.Log(ConnectionFactory.Instance.GetSapCompany().GetLastErrorDescription());
//                //else return true;
//            }
//            catch (Exception ex)
//            {
//                //Logger.Log(ex.Message);
//                return false;
//            }

//            //using (SqlConnection connection = new SqlConnection(
//            //        $"Server={_appSettings["SAPServer"]}; Database={_appSettings["SAPDatabase"]}; " +
//            //        $"User Id={_appSettings["SQLUser"]}; Password={_appSettings["SQLPassword"]}; Trusted_Connection=False;"))
//            //{
//            //    connection.Open();
//            //    SqlCommand command = new SqlCommand(updatePoDetail, connection);

//            //    command.Parameters.AddWithValue("@TrxNum", tpd.TrxNum);
//            //    command.Parameters.AddWithValue("@Sequence", tpd.Sequence);
//            //    command.Parameters.AddWithValue("@ItemCode", tpd.ItemCode);
//            //    command.Parameters.AddWithValue("@UnitPrice", tpd.PurchasePrice);
//            //    command.Parameters.AddWithValue("@Warehouse", tpd.WhsCode);
//            //    command.Parameters.AddWithValue("@Quantity", tpd.QtyAchat);
//            //    command.Parameters.AddWithValue("@ShipDate", tpd.ShipDate);
//            //    command.Parameters.AddWithValue("@UomEntry", tpd.UomEntry);
//            //    command.Parameters.AddWithValue("@LineTotal", tpd.LineTotal);
//            //    int numRows = command.ExecuteNonQuery();

//            //    if (numRows > 0) return true;
//            //}
//            return false;
//        }

//        //GetCardCode By from DB
//        public string GetCardCodeByCardName(Company EBSU, String CardName)
//        {
//            string result = "";

//            try
//            {
//                string SelectCardcode = $"select CardCode from [OCRD] where CardName=\'{CardName}\'";
//                SAPbobsCOM.Recordset Rset = (Recordset)EBSU.GetBusinessObject(BoObjectTypes.BoRecordset);
//                Rset.DoQuery(SelectCardcode);

//                if (Rset.Fields.Item("CardCode").Value.ToString().ToUpper() != "NULL")
//                    result = Rset.Fields.Item("CardCode").Value.ToString();
//            }
//            catch (Exception ex)
//            {
//                //Logger.Log(ex.Message);
//            }

//            //using (SqlConnection connection = new SqlConnection($"Server={_appSettings["SAPServer"]}; Database={_appSettings["SAPDatabase"]}; " +
//            //    $"User Id={_appSettings["SQLUser"]}; Password={_appSettings["SQLPassword"]}; Trusted_Connection=false;"))
//            //{
//            //    connection.Open();

//            //    using (SqlCommand cmd = new SqlCommand(SelectCardcode, connection))
//            //    {

//            //        // 2. set the command object so it knows
//            //        // to execute a stored procedure
//            //        //   cmd.CommandType = CommandType.StoredProcedure;

//            //        // 3. add parameter to command, which
//            //        // will be passed to the stored procedure
//            //        cmd.Parameters.Add(new SqlParameter("@CardName", CardName));

//            //        SqlDataReader reader = cmd.ExecuteReader();
//            //        if (reader.Read())
//            //        {
//            //            result = reader["CardCode"].ToString();
//            //        }
//            //    }

//            //}
//            return result;
//        }

//        //Lire tous les onglets de la base de données Developpement. La table d'origine est dbo.Onglet
//        public IList<Onglet> RetournerListeOnglets()
//        {
//            //-----------------START-OLD----------------------------------------------------------------------
//            //IList<Onglet> Onglets = new List<Onglet>();
//            ////using (SqlConnection connection = new SqlConnection(connectionStringDev))
//            ////{
//            ////   await connection.OpenAsync().ConfigureAwait(false);

//            ////ConnectionFactory.Instance.OpenSqlAsync();

//            //SqlCommand command = new SqlCommand(SelectAllOnglet, ConnectionFactory.Instance.GetSqlConnection("DeveloppementDB"));
//            //using (SqlDataReader reader = command.ExecuteReader())
//            //{
//            //    if (Onglets.Count == 0)
//            //    {

//            //        while (reader.Read())
//            //        {
//            //            if (!reader.IsDBNull(0))
//            //            {

//            //                Onglets.Add(
//            //                   new Onglet
//            //                   {
//            //                       Id = (int)reader["Id"],
//            //                       Description = reader["Description"].ToString()
//            //                   });
//            //            }
//            //        }

//            //    }
//            //}

//            //ConnectionFactory.Instance.OpenSqlSync();
//            //}
//            //return Onglets;
//            //-----------------END-OLD------------------------------------------------------------------------

//            IList<Onglet> Onglets = new List<Onglet>();

//            string fileName = _appSettings["AchatAutomatiserOngletsFilePath"];
//            string jsonString = "";
//            using (StreamReader r = new StreamReader(fileName, Encoding.GetEncoding("iso-8859-1")))
//                jsonString = r.ReadToEnd();
//            Onglets = JsonSerializer.Deserialize<List<Onglet>>(jsonString);

//            return Onglets;

//        }

//        /*Cette méthode s'occupe d'aller chercher les inventaires de la fonction sqlserver
//        dbo.f_Tbl_inv_matiere_premiere().
//        */
//        public List<Inventaire> RetournerListeInventaire()
//        {
//            List<Inventaire> inventaires = new List<Inventaire>();

//            var connection = _connectionFactory.GetSqlConnection("DeveloppementDB");
//            connection.OpenAsync();
            
//            var state = connection.State;
//            SqlCommand command = new SqlCommand(SelectInventaireMatierePremier, connection);
//            using (SqlDataReader reader = command.ExecuteReader())
//            {
//                if (inventaires.Count == 0 /*&& !isStarted*/)
//                {
//                    isStarted = true;

//                    while (reader.Read())
//                    {
//                        if (!reader.IsDBNull(0))
//                        {
//                            //On va chercher le dernier prix.
//                            var LastPurchasePrice = RetournerDernierPrixAchat(reader["CardCode"].ToString(), reader["ItemCode"].ToString());
//                            inventaires.Add(
//                                new Inventaire
//                                {
//                                    Annee = (int)reader["Annee"],
//                                    Semaine = (int)reader["Semaine"],
//                                    SemaineDebutant = (DateTime)reader["SemaineDebutant"],
//                                    ItemCode = reader["ItemCode"].ToString(),
//                                    ItemName = (!reader.IsDBNull("ItemName")) ? reader["ItemName"].ToString() : "",
//                                    ItmsGrpCod = (Int16)reader["ItmsGrpCod"],
//                                    ItmsGrpNam = reader["ItmsGrpNam"].ToString(),
//                                    InventaireDepart = (Decimal)reader["InventaireDepart"],
//                                    InvUOMname = reader["InvUOMname"].ToString(),
//                                    QtyCommande = (Decimal)reader["QtyCommande"],
//                                    QtyAchat = (Decimal)reader["QtyAchat"],
//                                    PurUOMname = reader["PurUOMname"].ToString(),
//                                    InventaireTheorique = (Decimal)reader["InventaireTheorique"],
//                                    CardCode = reader["CardCode"].ToString(),
//                                    CardName = reader["CardName"].ToString(),
//                                    WhsBOM = reader["whsBOM"].ToString(),

//                                    //On va chercher le dernier prix.
//                                    LastPurchasePrice = RetournerDernierPrixAchat(reader["CardCode"].ToString(), reader["ItemCode"].ToString())
//                                }) ;
//                        }
//                    }
//                    isStarted = false;
//                }

//                //ConnectionFactory.Instance.OpenSqlSync();
//            }
//            return inventaires;

//        }
//        public async Task<List<Inventaire>> RetournerListeInventaireAsync()
//        {
//            List<Inventaire> inventaires = new List<Inventaire>();

//            var connection = _connectionFactory.GetSqlConnection("DeveloppementDB");
//            connection.OpenAsync();
            
//            var state = connection.State;
//            SqlCommand command = new SqlCommand(SelectInventaireMatierePremier, connection);
//            using (SqlDataReader reader = await command.ExecuteReaderAsync())
//            {
//                if (inventaires.Count == 0)
//                {

//                    while (await reader.ReadAsync())
//                    {
//                        if (!reader.IsDBNull(0))
//                        {
//                            inventaires.Add(
//                                new Inventaire
//                                {
//                                    Annee = (int)reader["Annee"],
//                                    Semaine = (int)reader["Semaine"],
//                                    SemaineDebutant = (DateTime)reader["SemaineDebutant"],
//                                    ItemCode = reader["ItemCode"].ToString(),
//                                    ItemName = (!reader.IsDBNull("ItemName")) ? reader["ItemName"].ToString() : "",
//                                    ItmsGrpCod = (Int16)reader["ItmsGrpCod"],
//                                    ItmsGrpNam = reader["ItmsGrpNam"].ToString(),
//                                    InventaireDepart = (Decimal)reader["InventaireDepart"],
//                                    InvUOMname = reader["InvUOMname"].ToString(),
//                                    QtyCommande = (Decimal)reader["QtyCommande"],
//                                    QtyAchat = (Decimal)reader["QtyAchat"],
//                                    PurUOMname = reader["PurUOMname"].ToString(),
//                                    InventaireTheorique = (Decimal)reader["InventaireTheorique"],
//                                    CardCode = reader["CardCode"].ToString(),
//                                    CardName = reader["CardName"].ToString(),
//                                    WhsBOM = reader["whsBOM"].ToString(),

//                                    //On va chercher le dernier prix.
//                                    LastPurchasePrice = RetournerDernierPrixAchat(reader["CardCode"].ToString(), reader["ItemCode"].ToString())
//                                });
//                        }
//                    }

//                }

//                //ConnectionFactory.Instance.OpenSqlSync();
//            }
//            return inventaires;

//        }
//        //Cette méthode retourne une liste de categories.
//        public async Task<IList<Categorie>> RetournerListeCategorie()
//        {

//            List<Categorie> categories = new List<Categorie>();
//            //using (SqlConnection connection = new SqlConnection(connectionStringDev))
//            //{
//            //    await connection.OpenAsync().ConfigureAwait(false);

//            var connection = _connectionFactory.GetSqlConnection("DeveloppementDB");
//            connection.OpenAsync();

//            SqlCommand command = new SqlCommand(SelectCategories, connection);
//            using (SqlDataReader reader = command.ExecuteReader())
//            {
//                if (categories.Count == 0)
//                {

//                    while (await reader.ReadAsync())
//                    {
//                        if (!reader.IsDBNull(0))
//                        {
//                            categories.Add(
//                                     new Categorie
//                                     {
//                                         Id = (int)reader["Id"],
//                                         GroupeCode = (Int16)reader["CodeGroupeItem"],
//                                         GroupeName = reader["NomGroupeItem"].ToString(),
//                                         OngletId = (int)reader["Onglet_Fk_ID"]
//                                     });
//                        }

//                    }

//                }
//            }
            
//            //}
//            return categories;
//        }

//        //Remplir list categories des onglets
//        /*    public void AddCategorieWithTheirRespectiveOnglet(Onglet ong)
//            {
//                List<Categorie> category = new List<Categorie>();

//                if (ong != null)
//                {
//                    foreach (Categorie cat in RetournerListeCategorie().Result)
//                    {

//                        if (cat.OngletId == ong.Id)
//                        {
//                            cat.Onglet = ong;
//                            category.Add(cat);
//                        }
//                    }
//                    ong.NomGroupe = category;
//                }
//            }
//        */
//        //   public vaoid addOn

//        //Vérifier l'existence d'un onglet avant de l'ajouter dans la base de données
//        public Onglet VerifierSiOngletExiste(Onglet onglet)
//        {
//            Onglet ong = new Onglet();
//            //ong = RetournerListeOnglets().ToList().Find(x => x == onglet);
//            return ong;

//        }

//        //Ajouter les id étrangeres des onglets dans la table categorie
//        public void AjouterOngletIdDansCategories()
//        {
//            //Si ajoutée retourner ajouter.

//        }

//        //Lire tous les onglets de la base de données Developpement. La table d'origine est dbo.Onglet
//        public async Task<IList<BOM>> RetournerListeDocument(string documentNumber)
//        {
//            // Cette méthode retourne les informations de connexions à la base de données de données Developpement

//            IList<BOM> ExtractionBOM = new List<BOM>();
//            // Open the connection 
//            //using (SqlConnection connection = new SqlConnection(connectionStringDev))
//            //{
//            //await connection.OpenAsync().ConfigureAwait(false);

//            var connection = _connectionFactory.GetSqlConnection("DeveloppementDB");
//            connection.OpenAsync();

//            // 1. create a command object identifying
//            // the stored procedure
//            SqlCommand cmd = new SqlCommand(sp_ExtractBomPerPuchaseOrder, connection);

//            // 2. set the command object so it knows
//            // to execute a stored procedure
//            cmd.CommandType = CommandType.StoredProcedure;

//            // 3. add parameter to command, which
//            // will be passed to the stored procedure
//            cmd.Parameters.Add(new SqlParameter("@as_po_list", documentNumber));
//            cmd.Parameters.Add(new SqlParameter("@as_type_data", "ALL_CHILDS"));
//            cmd.Parameters.Add(new SqlParameter("@as_separator", ','));
//            cmd.Parameters.Add(new SqlParameter("@ab_debug", 0));


//            SqlDataReader reader = cmd.ExecuteReader();
//            while (await reader.ReadAsync())
//            {

//                ExtractionBOM.Add(
//                    new BOM
//                    {
//                        ChildDescription = reader["ChildDescription"].ToString(),
//                        ChildTotalQuantity = (Decimal)reader["ChildTotalQuantity"],
//                        ChildItemGroupName = reader["ChildItemGroupName"].ToString(),
//                        ChildItem = reader["ChildItem"].ToString()
//                    }
//                    );

//            }
            
//            //}
//            return ExtractionBOM;
//        }

//        /**/
//        //Retourner une liste de Wharesehouse avec leur adresse
//        public IList<OWHS_Wharehouse> RetournerListeOWHS_Wharehouses(Company EBSU)
//        {

//            List<OWHS_Wharehouse> wharehouses = new List<OWHS_Wharehouse>();

//            try
//            {
//                SAPbobsCOM.Recordset Rset = (Recordset)EBSU.GetBusinessObject(BoObjectTypes.BoRecordset);
//                Rset.DoQuery(SelectWarehouses);
//                Rset.MoveFirst();
//                while (!Rset.EoF)
//                {
//                    if (!Rset.Fields.Item(0).Value.ToString().ToUpper().Equals("NULL"))
//                    {
//                        if (Rset.Fields.Item("Inactive").Value.ToString().ToUpper().Equals("N"))
//                        {

//                            wharehouses.Add(
//                            new OWHS_Wharehouse
//                            {
//                                WharehouseCode = Rset.Fields.Item("WhsCode").Value.ToString(),
//                                WharehouseName = Rset.Fields.Item("WhsName").Value.ToString(),
//                                DropShip = Rset.Fields.Item("DropShip").Value.ToString(),
//                                Address = new Address
//                                {
//                                    Street = Rset.Fields.Item("Street").Value.ToString(),
//                                    ZipCode = Rset.Fields.Item("ZipCode").Value.ToString(),
//                                    City = Rset.Fields.Item("City").Value.ToString(),
//                                    Country = Rset.Fields.Item("Country").Value.ToString(),
//                                    State = Rset.Fields.Item("Country").Value.ToString(),
//                                    Block = Rset.Fields.Item("Block").Value.ToString()
//                                }
//                            });
//                        }
//                    }
//                    Rset.MoveNext();
//                }
//            }
//            catch (Exception ex)
//            {
//                Logger.Log(ex.Message);
//            }


//            //using (SqlConnection connection = new SqlConnection($"Server={_appSettings["SAPServer"]}; Database={_appSettings["SAPDatabase"]}; " +
//            //    $"User Id={_appSettings["SQLUser"]}; Password={_appSettings["SQLPassword"]}; Trusted_Connection=false;"))
//            //{
//            //    await connection.OpenAsync().ConfigureAwait(false);

//            //    SqlCommand command = new SqlCommand(SelectWarehouses, connection);
//            //    using (SqlDataReader reader = command.ExecuteReader())
//            //    {
//            //        if (wharehouses.Count == 0)
//            //        {

//            //            while (await reader.ReadAsync())
//            //            {
//            //                if (!reader.IsDBNull(0))
//            //                {

//            //                    if (reader["WhsName"].ToString() != "NE PAS UTILISER")
//            //                    {
//            //                        wharehouses.Add(
//            //                     new OWHS_Wharehouse
//            //                     {
//            //                         WharehouseCode = reader["WhsCode"].ToString(),
//            //                         WharehouseName = reader["WhsName"].ToString(),
//            //                         Address = new Address
//            //                         {
//            //                             Street = reader["Street"].ToString(),
//            //                             ZipCode = reader["ZipCode"].ToString(),
//            //                             City = reader["City"].ToString(),
//            //                             Country = reader["Country"].ToString(),
//            //                             State = reader["Country"].ToString(),
//            //                             Block = reader["Block"].ToString()
//            //                         }
//            //                     });
//            //                    }

//            //                }

//            //            }

//            //        }
//            //    }
//            //}
//            return wharehouses;
//        }
//        //Retourner une liste de Devise
//        public IList<OCRN_Currency> RetournerListeOCRN_Devises(Company EBSU)
//        {

//            List<OCRN_Currency> OCRN_Devise = new List<OCRN_Currency>();

//            try
//            {
//                SAPbobsCOM.Recordset Rset = (Recordset)EBSU.GetBusinessObject(BoObjectTypes.BoRecordset);
//                Rset.DoQuery(SelectPaymentMethod);
//                Rset.MoveFirst();
//                while (!Rset.EoF)
//                {
//                    if (Rset.Fields.Item(0).Value.ToString().ToUpper() != "NULL")
//                    {
//                        OCRN_Devise.Add(
//                                         new OCRN_Currency
//                                         {
//                                             ISOCurrencyCode = Rset.Fields.Item("ISOCurrCod").Value.ToString(),
//                                             CurrencyCode = Rset.Fields.Item("CurrCode").Value.ToString(),
//                                             CurrencyName = Rset.Fields.Item("CurrName").Value.ToString(),
//                                             ForeignName = Rset.Fields.Item("FrgnName").Value.ToString()
//                                         });
//                    }
//                    Rset.MoveNext();
//                }
//            }
//            catch (Exception ex)
//            {
//                //Logger.Log(ex.Message);
//            }


//            //using (SqlConnection connection = new SqlConnection($"Server={_appSettings["SAPServer"]}; Database={_appSettings["SAPDatabase"]}; " +
//            //    $"User Id={_appSettings["SQLUser"]}; Password={_appSettings["SQLPassword"]}; Trusted_Connection=false;"))
//            //{
//            //    await connection.OpenAsync().ConfigureAwait(false);

//            //    SqlCommand command = new SqlCommand(SelectDevises, connection);
//            //    using (SqlDataReader reader = command.ExecuteReader())
//            //    {
//            //        if (OCRN_Devise.Count == 0)
//            //        {

//            //            while (await reader.ReadAsync())
//            //            {
//            //                if (!reader.IsDBNull(0))
//            //                {
//            //                    OCRN_Devise.Add(
//            //                             new OCRN_Currency
//            //                             {
//            //                                 ISOCurrencyCode = reader["ISOCurrCod"].ToString(),
//            //                                 CurrencyCode = reader["CurrCode"].ToString(),
//            //                                 CurrencyName = reader["CurrName"].ToString(),
//            //                                 ForeignName = reader["FrgnName"].ToString()
//            //                             });
//            //                }

//            //            }

//            //        }
//            //    }
//            //}
//            return OCRN_Devise;
//        }
//        //Retourner une liste de langue
//        public IList<OLNG_Language> RetournerListeOLNG_Languages(Company EBSU)
//        {

//            List<OLNG_Language> OLNG_Languages = new List<OLNG_Language>();

//            try
//            {
//                SAPbobsCOM.Recordset Rset = (Recordset)EBSU.GetBusinessObject(BoObjectTypes.BoRecordset);
//                Rset.DoQuery(SelectPaymentMethod);
//                Rset.MoveFirst();
//                while (!Rset.EoF)
//                {
//                    if (Rset.Fields.Item(0).Value.ToString().ToUpper() != "NULL")
//                    {
//                        OLNG_Languages.Add(
//                                         new OLNG_Language
//                                         {

//                                             Code = int.Parse(Rset.Fields.Item("Code").Value.ToString()),
//                                             ShortName = Rset.Fields.Item("ShortName").Value.ToString(),
//                                             Name = Rset.Fields.Item("Name").Value.ToString(),
//                                             SysLang = int.Parse(Rset.Fields.Item("SysLang").Value.ToString())
//                                         });
//                    }
//                    Rset.MoveNext();
//                }
//            }
//            catch (Exception ex)
//            {
//                //Logger.Log(ex.Message);
//            }

//            //using (SqlConnection connection = new SqlConnection($"Server={_appSettings["SAPServer"]}; Database={_appSettings["SAPDatabase"]}; " +
//            //    $"User Id={_appSettings["SQLUser"]}; Password={_appSettings["SQLPassword"]}; Trusted_Connection=false;"))
//            //{
//            //    await connection.OpenAsync().ConfigureAwait(false);

//            //    SqlCommand command = new SqlCommand(SelectLanguage, connection);
//            //    using (SqlDataReader reader = command.ExecuteReader())
//            //    {
//            //        if (OLNG_Languages.Count == 0)
//            //        {

//            //            while (await reader.ReadAsync())
//            //            {
//            //                if (!reader.IsDBNull(0))
//            //                {
//            //                    OLNG_Languages.Add(
//            //                             new OLNG_Language
//            //                             {

//            //                                 Code = (int)reader["Code"],
//            //                                 ShortName = reader["ShortName"].ToString(),
//            //                                 Name = reader["Name"].ToString(),
//            //                                 SysLang = (int)reader["SysLang"]
//            //                             });
//            //                }

//            //            }

//            //        }
//            //    }
//            //}
//            return OLNG_Languages;
//        }

//        //Retourner une liste de termes de paiement
//        public IList<OCTG_PaymentTerm> RetournerListeOCTG_PaymentTerms(Company EBSU)
//        {
//            List<OCTG_PaymentTerm> OCTG_PaymentTerms = new List<OCTG_PaymentTerm>();


//            try
//            {
//                SAPbobsCOM.Recordset Rset = (Recordset)EBSU.GetBusinessObject(BoObjectTypes.BoRecordset);
//                Rset.DoQuery(SelectPaymentMethod);
//                Rset.MoveFirst();
//                while (!Rset.EoF)
//                {
//                    if (Rset.Fields.Item(0).Value.ToString().ToUpper() != "NULL")
//                    {
//                        OCTG_PaymentTerms.Add(
//                                 new OCTG_PaymentTerm
//                                 {
//                                     PaymentTermCode = Rset.Fields.Item("PymntGroup").Value.ToString(),
//                                     GroupeNumber = Int16.Parse(Rset.Fields.Item("GroupNum").Value.ToString())
//                                 });
//                    }
//                    Rset.MoveNext();
//                }
//            }
//            catch (Exception ex)
//            {
//                //Logger.Log(ex.Message);
//            }


//            //using (SqlConnection connection = new SqlConnection($"Server={_appSettings["SAPServer"]}; Database={_appSettings["SAPDatabase"]}; " +
//            //    $"User Id={_appSettings["SQLUser"]}; Password={_appSettings["SQLPassword"]}; Trusted_Connection=false;"))
//            //{
//            //    await connection.OpenAsync().ConfigureAwait(false);

//            //    SqlCommand command = new SqlCommand(SelectPaymentMethod, connection);
//            //    using (SqlDataReader reader = command.ExecuteReader())
//            //    {
//            //        if (OCTG_PaymentTerms.Count == 0)
//            //        {
//            //            while (await reader.ReadAsync())
//            //            {
//            //                if (!reader.IsDBNull(0))
//            //                {
//            //                    OCTG_PaymentTerms.Add(
//            //                             new OCTG_PaymentTerm
//            //                             {
//            //                                 PaymentTermCode = reader["PymntGroup"].ToString(),
//            //                                 GroupeNumber = (Int16)reader["GroupNum"]
//            //                             });
//            //                }
//            //            }

//            //        }
//            //    }
//            //}
//            return OCTG_PaymentTerms;
//        }

//        //Retourner une liste de termes de paiements
//        public IList<OSHP_TransportMethod> RetournerListeOSHP_TransportMethod(Company EBSU)
//        {
//            List<OSHP_TransportMethod> OSHP_TransportMethods = new List<OSHP_TransportMethod>();

//            try
//            {
//                SAPbobsCOM.Recordset Rset = (Recordset)EBSU.GetBusinessObject(BoObjectTypes.BoRecordset);
//                Rset.DoQuery(SelectTRPMethod);
//                Rset.MoveFirst();
//                while (!Rset.EoF)
//                {
//                    if (Rset.Fields.Item(0).Value.ToString().ToUpper() != "NULL")
//                    {
//                        OSHP_TransportMethods.Add(
//                                         new OSHP_TransportMethod
//                                         {
//                                             TransportCode = Int16.Parse(Rset.Fields.Item("TrnspCode").Value.ToString()),
//                                             TransportName = Rset.Fields.Item("TrnspName").Value.ToString(),
//                                             WebSite = Rset.Fields.Item("WebSite").Value.ToString()
//                                         });
//                    }
//                    Rset.MoveNext();
//                }
//            }
//            catch (Exception ex)
//            {
//                //Logger.Log(ex.Message);
//            }


//            //using (SqlConnection connection = new SqlConnection($"Server={_appSettings["SAPServer"]}; Database={_appSettings["SAPDatabase"]}; " +
//            //    $"User Id={_appSettings["SQLUser"]}; Password={_appSettings["SQLPassword"]}; Trusted_Connection=false;"))
//            //{
//            //    await connection.OpenAsync().ConfigureAwait(false);

//            //    SqlCommand command = new SqlCommand(SelectTRPMethod, connection);
//            //    using (SqlDataReader reader = command.ExecuteReader())
//            //    {
//            //        if (OSHP_TransportMethods.Count == 0)
//            //        {
//            //            while (await reader.ReadAsync())
//            //            {
//            //                if (!reader.IsDBNull(0))
//            //                {
//            //                    OSHP_TransportMethods.Add(
//            //                             new OSHP_TransportMethod
//            //                             {
//            //                                 TransportCode = (Int16)reader["TrnspCode"],
//            //                                 TransportName = reader["TrnspName"].ToString(),
//            //                                 WebSite = reader["WebSite"].ToString()
//            //                             });
//            //                }
//            //            }
//            //        }
//            //    }
//            //}
//            return OSHP_TransportMethods;
//        }

//        public Decimal RetournerDernierPrixAchat(String CardCode, String ItemCode)
//        {
//            Decimal result = 0;


//            string Get_SAP_Last_Purchase = $"Select [Developpement].[dbo].[f_Get_Sap_Last_Purchase_Price](\'{CardCode}\',\'{ItemCode}\') AS LastPurchasePrice";
//            try
//            {
//                using (SqlCommand cmd = new SqlCommand(Get_SAP_Last_Purchase, _connectionFactory.GetSqlConnection("DeveloppementDB")))
//                {
//                    SqlParameter parameter1 = new SqlParameter();
//                    SqlParameter parameter2 = new SqlParameter();
//                    parameter1.ParameterName = "@CardCode";
//                    parameter2.ParameterName = "@ItemCode";
//                    parameter1.SqlDbType = SqlDbType.NVarChar;
//                    parameter2.SqlDbType = SqlDbType.NVarChar;
//                    parameter1.Value = CardCode;
//                    parameter2.Value = ItemCode;

//                    cmd.Parameters.Add(parameter1);
//                    cmd.Parameters.Add(parameter2);

//                    if (cmd.ExecuteScalar() != System.DBNull.Value)
//                    {
//                        result = (Decimal)cmd.ExecuteScalar();
//                    }
//                    else result = 0;
//                }

//                //SAPbobsCOM.Recordset Rset = (Recordset)ConnectionFactory.Instance.GetSapCompany().GetBusinessObject(BoObjectTypes.BoRecordset);
//                //Rset.DoQuery(Get_SAP_Last_Purchase);

//                //if (Rset.Fields.Item(0).Value.ToString().ToUpper() != "NULL")
//                //    result = decimal.Parse(Rset.Fields.Item("NumAtCard").Value.ToString());
//                //else
//                //    result = 0;
//            }
//            catch (Exception ex)
//            {
//                //Logger.Log(ex.Message + " " + Get_SAP_Last_Purchase);
//            }

//            //using (SqlConnection connection = new SqlConnection($"Server={_appSettings["SAPServer"]}; Database={_appSettings["Developpement"]}; " +
//            //    $"User Id={_appSettings["SQLUser"]}; Password={_appSettings["SQLPassword"]}; Trusted_Connection=false;"))
//            //{
//            //    connection.Open();

//            //    using (SqlCommand cmd = new SqlCommand(Get_SAP_Last_Purchase, connection))
//            //    {

//            //        SqlParameter parameter1 = new SqlParameter();
//            //        SqlParameter parameter2 = new SqlParameter();
//            //        parameter1.ParameterName = "@CardCode";
//            //        parameter2.ParameterName = "@ItemCode";
//            //        parameter1.SqlDbType = SqlDbType.NVarChar;
//            //        parameter2.SqlDbType = SqlDbType.NVarChar;
//            //        parameter1.Value = CardCode;
//            //        parameter2.Value = ItemCode;

//            //        cmd.Parameters.Add(parameter1);
//            //        cmd.Parameters.Add(parameter2);

//            //        if (cmd.ExecuteScalar() != System.DBNull.Value)
//            //        {
//            //            result = (Decimal)cmd.ExecuteScalar();
//            //        }
//            //        else result = 0;




//            //    }
//            //}
//            return result;
//        }


//        public string GetLastReferenceFromSAPOPOR(Company EBSU)
//        {
//            string result = "";

//            try
//            {
//                SAPbobsCOM.Recordset Rset = (Recordset)EBSU.GetBusinessObject(BoObjectTypes.BoRecordset);
//                Rset.DoQuery(SelectReferenceNumber);

//                result = Rset.Fields.Item("NumAtCard").Value.ToString();
//            }
//            catch (Exception ex)
//            {
//                //Logger.Log(ex.Message);
//            }
//            return result;

//            //using (SqlConnection connection = new SqlConnection($"Server={_appSettings["SAPServer"]}; Database={_appSettings["SAPDatabase"]}; " +
//            //    $"User Id={_appSettings["SQLUser"]}; Password={_appSettings["SQLPassword"]}; Trusted_Connection=false;"))
//            //{
//            //    connection.Open();

//            //    using (SqlCommand cmd = new SqlCommand(SelectReferenceNumber, connection))
//            //    {
//            //        SqlDataReader reader = cmd.ExecuteReader();

//            //        if (reader.Read())
//            //        {
//            //            result = reader["NumAtCard"].ToString();
//            //        }

//            //    }
//            //}

//            //return result;
//        }
//        //Get The last reference Number From EBSU2.dbo.OPOR
//        public string GetLastReferenceNumber(Company EBSU)
//        {
//            return GetLastReferenceFromSAPOPOR(EBSU);

//        }
//        //public string GetLastReferenceFromWEBCAB()
//        //{
//        //    string result = "";

//        //    using (SqlConnection connection = new SqlConnection($"Server={_appSettings["SAPServer"]}; Database={_appSettings["Web_Cab_DB"]}; " +
//        //        $"User Id={_appSettings["SQLUser"]}; Password={_appSettings["SQLPassword"]}; Trusted_Connection=false;"))
//        //    {
//        //        connection.Open();

//        //        using (SqlCommand cmd = new SqlCommand(SelectReferenceNumberHeader, connection))
//        //        {
//        //            SqlDataReader reader = cmd.ExecuteReader();

//        //            if (reader.Read())
//        //            {
//        //                result = reader["NumAtCard"].ToString();
//        //            }

//        //        }
//        //    }
//        //    return result;
//        //}


//        //Write inserted Reference to OCRN table database
//        public string SetPoReferenceNumberToSendToDatabase(Company EBSU, string UserReference)
//        {
//            var referenceNumberToSaved = 0;
//            var firstPart = "";
//            var secondPart = 0;
//            var thirdPart = "";
//            //Change any character to "-"
//            var reference = Regex.Replace(UserReference, @"[^0-9a-zA-Z]+", "-");
//            referenceNumberToSaved = ReferenceNumberSetByUser(reference);
//            firstPart = PartOfReference(UserReference);
//            //Compare the user input and incremented it to one if less than the database reference number

//            while (ReferenceNumberSetByUser(GetLastReferenceNumber(EBSU)) >= referenceNumberToSaved)
//            {
//                referenceNumberToSaved = referenceNumberToSaved + 1;
//            }
//            //Write referenceNumberToSaved  to Dedicated table in database
//            secondPart = referenceNumberToSaved;
//            var length = firstPart.Length + secondPart.ToString().Length + 2;
//            if (length < UserReference.Length)
//            {
//                thirdPart = UserReference.Substring(length);
//            }

//            if (firstPart == "vide") { firstPart = ""; }

//            return ConcatenateReferencePart(firstPart, secondPart, thirdPart).ToUpper();
//        }

//        //This method is used for visualization purpose only
//        public int ReturnReferenceNumberIncrementedToUser(Company EBSU)
//        {

//            var posStart = 0;
//            var firstPartOfReference = "";

//            var LastRefenceNumber = "";
//            var reference = "";

//            var secondPart = "";

//            if (GetLastReferenceNumber(EBSU) == "")
//            {
//                LastRefenceNumber = "ABC-00000-ABC"; //Default value in case No data found in the database.
//            }
//            else LastRefenceNumber = GetLastReferenceNumber(EBSU);


//            reference = Regex.Replace(LastRefenceNumber, @"[^0-9a-zA-Z]+", "-");

//            //Get the number and increment it 
//            if (!reference.Equals(""))
//            {
//                //Trim the reference starts from the '-' Carachter.
//                posStart = reference.IndexOf('-') + 1;

//                firstPartOfReference = reference.Substring(posStart);

//                if (firstPartOfReference.IndexOf('-') > 0)
//                {
//                    secondPart = firstPartOfReference.Substring(0, firstPartOfReference.IndexOf('-'));
//                }
//                else secondPart = firstPartOfReference;

//            }
//            //Attribution de la valeur de la troisième partie du numéro de référence

//            var result = int.Parse(secondPart);
//            return result;
//        }
//        //Separation of the user input in three part before here
//        public int ReferenceNumberSetByUser(String UserReferenceNumber)
//        {
//            var posStart = 0;
//            var firstPartOfReference = "";
//            var result = 0;
//            var LastRefenceNumber = "";
//            var reference = "";

//            var secondPart = "";


//            LastRefenceNumber = UserReferenceNumber;
//            reference = Regex.Replace(LastRefenceNumber, @"[^0-9a-zA-Z]+", "-");

//            //Get the number and increment it 
//            if (!reference.Equals(""))
//            {
//                //Trim the reference starts from the '-' Carachter.
//                posStart = reference.IndexOf('-') + 1;

//                firstPartOfReference = reference.Substring(posStart);

//                if (firstPartOfReference.IndexOf('-') > 0)
//                {
//                    secondPart = firstPartOfReference.Substring(0, firstPartOfReference.IndexOf('-'));
//                }
//                else secondPart = firstPartOfReference;

//            }
//            //Attribution de la valeur de la troisième partie du numéro de référence
//            if (secondPart != "")
//            {
//                result = int.Parse(secondPart);
//            }
//            return result;
//        }

//        public string ConcatenateReferencePart(string firstPart, int secondPart, string thirdPart)
//        {
//            return firstPart + "-" + secondPart + "-" + thirdPart;
//        }
//        public string PartOfReference(string reference)
//        {
//            var part = "";
//            if (reference != "" && reference.IndexOf('-') - 1 > 0)
//            {
//                part = reference.Substring(0, reference.IndexOf('-'));
//            }
//            else part = "vide";
//            return part;
//        }
//    }
//}


