
//using EBSU_API.Helpers;
//using EBSUStandardLibrary;
//using EBSUStandardLibrary.Utilities;
//using Microsoft.Extensions.Configuration;
//using SAPbobsCOM;
//using System;
//using System.Collections.Generic;
//using System.Data.SqlClient;
//using System.IO;
//using System.Threading.Tasks;
//using Microsoft.Data.SqlClient;

//namespace EBSU_API.Services
//{
//    public class ItemService
//    {
//        private IConfigurationRoot SqlQueries { get; }

//        private string GetSqlQuery(string name)
//        {
//            return SqlQueries[$"ItemService:{name}"];
//        }

//        private ItemService()
//        {
//            var configurationBuilder = new ConfigurationBuilder();
//            var path = Path.Combine(Directory.GetCurrentDirectory(), "sqlQueries.json");
//            configurationBuilder.AddJsonFile(path, false);
//            SqlQueries = configurationBuilder.Build();
//        }

//        public static ItemService Instance { get; } = new ItemService();



//        //Prendre un item de la base de données SAPDb.dbo.OITM et le retourner.
//        public Item GetItemByItemCode(Company EBSU, string ItemCode, string WhsCode)
//        {
//            Item result = null;


//            try
//            {
//                string GetItemByItemCodeRequest = $"SELECT * FROM OITM WHERE ItemCode = \'{ItemCode}\' ";//Get Item By Item Code


//                SAPbobsCOM.Recordset Rset = (Recordset)EBSU.GetBusinessObject(BoObjectTypes.BoRecordset);
//                Rset.DoQuery(GetItemByItemCodeRequest);

//                if (Rset.RecordCount == 0) return null;

//                result = new Item()
//                {
//                    ItemCode = Rset.Fields.Item("ItemCode").Value.ToString(),
//                    QuantityOnHand = 0,
//                    ItemName = Rset.Fields.Item("ItemName").Value.ToString(),
//                    DefaultQuantity = decimal.Parse(Rset.Fields.Item("U_EBSU_MFG_QTY_PAR_PALETTE").Value.ToString()),
//                    CntUnitMsr = Rset.Fields.Item("CntUnitMsr").Value.ToString(),
//                    NumIncnt = decimal.Parse(Rset.Fields.Item("NumIncnt").Value.ToString())
//                };
//            }
//            catch (Exception ex)
//            {
//                Logger.Log(ex.Message);
//            }

//            return result;//Si null on n'a une erreur sinon on procède.

//            //using (SqlConnection connection = new SqlConnection(
//            ///*  $"Server={appSettings["SAPServer"]}; Database={appSettings["SAPDatabase"]}; " +
//            //  $"User Id={appSettings["SQLUser"]}; Password={appSettings["SQLPassword"]}; Trusted_Connection=False;"))*/
//            //$"Server={appSettings["SAPServer"]}; Database={appSettings["SAPDatabase"]}; " +
//            //$"User Id={appSettings["SQLUser"]}; Password={appSettings["SQLPassword"]}; Trusted_Connection=False;"))
//            //{

//            //    connection.Open();
//            //    SqlCommand command = new SqlCommand(GetItemByItemCodeRequest, connection);


//            //    command.Parameters.AddWithValue("@ItemCode", ItemCode);


//            //    using (SqlDataReader reader = command.ExecuteReader())
//            //    {
//            //        if (!reader.HasRows) return null;
//            //        /*if (!reader.Read())
//            //                 throw new InvalidOperationException("No records were returned.");*/

//            //        reader.Read();
//            //        //result = new Item
//            //        //{
//            //        //    ItemCode = reader["ItemCode"].ToString(),
//            //        //    QuantityOnHand = 0,
//            //        //    ItemName = reader["ItemName"].ToString(),
//            //        //    DefaultQuantity = Int32.Parse(reader["U_EBSU_MFG_QTY_PAR_PALETTE"].ToString()),
//            //        //    CntUnitMsr = reader["CntUnitMsr"].ToString(),
//            //        //    NumIncnt = decimal.Parse(reader["NumIncnt"].ToString())
//            //        //};
//            //        result = new Item();
//            //        result.ItemCode = reader["ItemCode"].ToString();
//            //        result.QuantityOnHand = 0;
//            //        result.ItemName = reader["ItemName"].ToString();
//            //        result.DefaultQuantity = Int32.Parse(reader["U_EBSU_MFG_QTY_PAR_PALETTE"].ToString());
//            //        //(!reader.IsDBNull(1)) ? Int32.Parse(reader["U_EBSU_MFG_QTY_PAR_PALETTE"].ToString()) : -1
//            //        result.CntUnitMsr = reader["CntUnitMsr"].ToString();
//            //        result.NumIncnt = decimal.Parse(reader["NumIncnt"].ToString());

//            //        if (reader.Read())
//            //            throw new InvalidOperationException("Multiple records were returned.");


//            //    }
//            //    return result;
//            //}
//        }

//        /// <summary>
//        /// get all ScanEntries from the SQL DataBase and place it in a JSON Serialize file
//        /// </summary>
//        /// <returns>return a list of all ScanEntries</returns>
//        ///
//        public List<Scan> GetScanEntries(int maxDays)
//        {
//            List<Scan> result = new List<Scan>();
//            //using (SqlConnection connection = new SqlConnection(
//            //    $"Server={appSettings["TransactionServer"]}; Database={appSettings["TransactionDatabase"]}; " +
//            //    $"User Id={appSettings["SQLUser"]}; Password={appSettings["SQLPassword"]}; Trusted_Connection=false;"))
//            //{

//            SqlCommand command = new SqlCommand(string.Format(GetSqlQuery("GetScanEntriesQueries"), maxDays), ConnectionFactory.Instance.GetSqlConnection("TransactionDatabase"));

//            using (SqlDataReader reader = command.ExecuteReader())
//            {
//                if (!reader.HasRows) return null;


//                while (reader.Read())
//                {
//                    if (!reader.IsDBNull(0))
//                    {
//                        result.Add(new Scan
//                        {
//                            Id = Int32.Parse(reader["Id"].ToString()),
//                            WhsCode = reader["WhsCode"].ToString(),
//                            LocalisationCode = reader["LocalisationCode"].ToString(),
//                            ItemCode = reader["ItemCode"].ToString(),
//                            ItemName = reader["ItemName"].ToString(),
//                            QtyOnHand = decimal.Parse(reader["QtyOnHand"].ToString()),
//                            Convertion = decimal.Parse(reader["Convertion"].ToString()),
//                            Qty_Palette = decimal.Parse(reader["Qty_Palette"].ToString()),
//                            Uom = reader["Uom"].ToString(),
//                            UserName = reader["UserName"].ToString(),
//                            CreateDate = DateTime.Parse(reader["CreateDate"].ToString())
//                        });
//                    }
//                }

//                reader.Close();
//            }
//            command.Dispose();

//            //}
//            return result;//Si null on n'a une erreur sinon on procède.
//        }

//        internal Scan GetScanEntry(int id)
//        {
//            try
//            {
//                Scan result = null;

//                SqlCommand command = new SqlCommand(GetSqlQuery("GetScanEntriesQueries") + $" where Id ={id}",
//                    ConnectionFactory.Instance.GetSqlConnection("TransactionDatabase"));

//                using (SqlDataReader reader = command.ExecuteReader())
//                {
//                    if (!reader.HasRows) return null;

//                    reader.Read();
//                    result = new Scan
//                    {
//                        Id = Int32.Parse(reader["Id"].ToString()),
//                        WhsCode = reader["WhsCode"].ToString(),
//                        LocalisationCode = reader["LocalisationCode"].ToString(),
//                        ItemCode = reader["ItemCode"].ToString(),
//                        ItemName = reader["ItemName"].ToString(),
//                        QtyOnHand = decimal.Parse(reader["QtyOnHand"].ToString()),
//                        Convertion = decimal.Parse(reader["Convertion"].ToString()),
//                        Qty_Palette = decimal.Parse(reader["Qty_Palette"].ToString()),
//                        Uom = reader["Uom"].ToString(),
//                        UserName = reader["UserName"].ToString(),
//                        CreateDate = DateTime.Parse(reader["CreateDate"].ToString())
//                    };

//                    reader.Close();
//                }

//                command.Dispose();

//                //}
//                return result; //Si null on n'a une erreur sinon on procède.
//            }
//            catch (Exception e)
//            {
//                Logger.Log(e.Message);
//                return null;
//            }
//        }

//        //Peut être appellée plusieurs fois.
//        internal void InsertOITWSQL(Company EBSU, Item item, String WhsCode)
//        {

//            try
//            {
//                string InsertOITW = $"UPDATE [OITW] SET OnHand=\'{item.QuantityOnHand}\' where ItemCode=\'{item.ItemCode}\' And WhsCode=\'{WhsCode}\'";
//                string getItemQty = $"SELECT OnHand FROM [OITW] WHERE ItemCode=\'{item.ItemCode}\' And WhsCode=\'{WhsCode}\'";

//                SAPbobsCOM.Recordset Rset = (Recordset)EBSU.GetBusinessObject(BoObjectTypes.BoRecordset);
//                Rset.DoQuery(getItemQty);

//                var test = Rset.Fields.Item("OnHand").Value.ToString();

//                int qty = int.Parse(Rset.Fields.Item("OnHand").Value.ToString());

//                int diff = (int)item.QuantityOnHand - qty;
//                if (diff < 0)
//                {
//                    SAPbobsCOM.Documents manualIssue = (Documents)EBSU.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oInventoryGenExit);
//                    manualIssue.Lines.ItemCode = item.ItemCode;
//                    manualIssue.Lines.WarehouseCode = WhsCode;
//                    manualIssue.Lines.Quantity = Math.Abs(diff);
//                    manualIssue.Comments = $"Cycle Adjustement : {DateTime.Now}";
//                    // this is in case the inStockQty is insuficient or negative
//                    manualIssue.Lines.BinAllocations.AllowNegativeQuantity = SAPbobsCOM.BoYesNoEnum.tYES;
//                    manualIssue.Lines.BinAllocations.Quantity = Math.Abs(diff);
//                    manualIssue.Add();
//                }
//                else
//                {
//                    SAPbobsCOM.Documents manualIssue = (Documents)EBSU.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oInventoryGenEntry);
//                    manualIssue.Lines.ItemCode = item.ItemCode;
//                    manualIssue.Lines.WarehouseCode = WhsCode;
//                    manualIssue.Lines.Quantity = Math.Abs(diff);
//                    manualIssue.Comments = $"Cycle Adjustement : {DateTime.Now}";
//                    // this is in case the inStockQty is insuficient or negative
//                    manualIssue.Lines.BinAllocations.AllowNegativeQuantity = SAPbobsCOM.BoYesNoEnum.tYES;
//                    manualIssue.Lines.BinAllocations.Quantity = Math.Abs(diff);
//                    manualIssue.Add();
//                }
//            }
//            catch (Exception ex)
//            {
//                Logger.Log(ex.Message);
//            }

//            var erreur = EBSU.GetLastErrorDescription();

//            //using (SqlConnection connection = new SqlConnection(
//            //       /*   $"Server={appSettings["SAPServer"]}; Database={appSettings["SAPDatabase"]}; " +
//            //          $"User Id={appSettings["SQLUser"]}; Password={appSettings["SQLPassword"]}; Trusted_Connection=False;"))*/
//            //       $"Server={appSettings["SAPServer"]}; Database={appSettings["SAPDatabase"]}; " +
//            //       $"User Id={appSettings["SQLUser"]}; Password={appSettings["SQLPassword"]}; Trusted_Connection=False;"))
//            //{
//            //    connection.Open();
//            //    SqlCommand command = new SqlCommand(InsertOITW, connection);

//            //    command.Parameters.AddWithValue("@WharehouseCode", WhsCode);
//            //    command.Parameters.AddWithValue("@QtyOnHand", item.QuantityOnHand);
//            //    command.Parameters.AddWithValue("@ItemCode", item.ItemCode);
//            //    command.ExecuteNonQuery();
//            //}
//        }

//        internal int InsertScanEntry(Scan value)
//        {
//            try
//            {
//                //using (SqlConnection connection = new SqlConnection(
//                //        $"Server={appSettings["TransactionServer"]}; Database={appSettings["TransactionDatabase"]}; " +
//                //        $"User Id={appSettings["SQLUser"]}; Password={appSettings["SQLPassword"]}; Trusted_Connection=False;"))
//                //{
//                SqlCommand command = new SqlCommand(GetSqlQuery("InsertScanEntryQuery"),
//                    ConnectionFactory.Instance.GetSqlConnection("TransactionDatabase"));

//                command.Parameters.AddWithValue("@WhsCode", value.WhsCode);
//                command.Parameters.AddWithValue("@LocalisationCode", value.LocalisationCode);
//                command.Parameters.AddWithValue("@ItemCode", value.ItemCode);
//                command.Parameters.AddWithValue("@ItemName", value.ItemName);
//                command.Parameters.AddWithValue("@QtyOnHand", value.QtyOnHand);
//                command.Parameters.AddWithValue("@Convertion", value.Convertion);
//                command.Parameters.AddWithValue("@Qty_Palette", value.Qty_Palette);
//                command.Parameters.AddWithValue("@Uom", value.Uom);
//                command.Parameters.AddWithValue("@UserName", value.UserName);

//                Decimal output = (Decimal)command.ExecuteScalar();
//                int outInt = Decimal.ToInt32(output);
//                return outInt;
//            }
//            catch (Exception e)
//            {
//                Logger.Log(e.Message);
//                return -1;
//            }
//            //command.ExecuteNonQuery();
//            //}
//        }

//        /// <summary>
//        /// met a jours les quantiter dans la table ScanEntries
//        /// </summary>
//        /// <param name="id"></param>
//        /// <param name="qty"></param>
//        /// <returns> un boolean selon la reusite de l'operation</returns>
//        internal async Task<bool> SaveQuantity(int id, int qty)
//        {
//            //using (SqlConnection connection = new SqlConnection(
//            //        $"Server={appSettings["TransactionServer"]}; Database={appSettings["TransactionDatabase"]}; " +
//            //        $"User Id={appSettings["SQLUser"]}; Password={appSettings["SQLPassword"]}; Trusted_Connection=False;"))
//            //{
//            //connection.Open();

//            SqlCommand command = new SqlCommand(GetSqlQuery("UpdateQtyScan"), ConnectionFactory.Instance.GetSqlConnection("TransactionDatabase"));

//            command.Parameters.AddWithValue("@id", id);
//            command.Parameters.AddWithValue("@qty", qty);
//            await command.ExecuteNonQueryAsync().ConfigureAwait(false);
//            return true;
//        }

//        /*Doit être appellée une seule fois. Seulement à la fin de l'inventaire d'un produit que cette méthode doit-être excutée.
//         * Sinon la somme sera dans OITM SERA ERRONÉE*/



//        /*--------------------------------------------------------------------------------------------------------------------------------------*/
//        /// <summary>
//        /// not in use at this moment and obsolet
//        /// </summary>
//        /// <returns></returns>
//        internal bool UpdateOITMByItem(Company EBSU, Item item)
//        {
//            //bool updated = false;

//            try
//            {
//                string UpdateOITM = $"UPDATE [OITM] SET OnHand=\'{GetSumOnHand(EBSU, item.ItemCode)}\' WHERE ItemCode=\'{item.ItemCode}\'";

//                SAPbobsCOM.Recordset Rset = (Recordset)EBSU.GetBusinessObject(BoObjectTypes.BoRecordset);
//                Rset.DoQuery(UpdateOITM);

//                return true;
//            }
//            catch (Exception ex)
//            {
//                Logger.Log(ex.Message);
//                return false;
//            }


//            //using (SqlConnection connection = new SqlConnection(
//            //    $"Server={appSettings["SAPServer"]}; Database={appSettings["SAPDatabase"]}; " +
//            //    $"User Id={appSettings["SQLUser"]}; Password={appSettings["SQLPassword"]}; Trusted_Connection=False;"))
//            //{
//            //    connection.Open();
//            //    SqlCommand command = new SqlCommand(UpdateOITM, connection);
//            //    command.Parameters.AddWithValue("@ItemCode", item.ItemCode);
//            //    command.Parameters.AddWithValue("@SumOnHand", GetSumOnHand(item.ItemCode));

//            //    int a = command.ExecuteNonQuery();

//            //    if (a != 0)
//            //    {
//            //        updated = true;
//            //    }
//            //}
//            //return updated;
//        }
//        /*---------------------------------------------------------------------------------------------------------------------------------------*/



//        /*
//         * retourne un dictionnaire de wharehouse code comme clé et WhsName comme valeur.
//        */
//        public Dictionary<string, string> GetWhsNameAndCode(Company EBSU)
//        {

//            Dictionary<string, string> result = new Dictionary<string, string>();

//            try
//            {
//                string GetWharehouseNameAndCode = "SELECT WhsCode, WhsName FROM OWHS where Inactive = 'N'";

//                SAPbobsCOM.Recordset Rset = (Recordset)EBSU.GetBusinessObject(BoObjectTypes.BoRecordset);
//                Rset.DoQuery(GetWharehouseNameAndCode);

//                Rset.MoveFirst();
//                while (!Rset.EoF)
//                {
//                    //if (!Rset.Fields.Item(1).Value.ToString().Equals("NE PAS UTILISER"))
//                    //{
//                    result.Add(Rset.Fields.Item(0).Value.ToString(), Rset.Fields.Item(1).Value.ToString());
//                    //}
//                    //Fill PO List
//                    Rset.MoveNext();
//                };
//            }
//            catch (Exception ex)
//            {
//                Logger.Log(ex.Message);
//            }
//            return result;


//            //using (SqlConnection connection = new SqlConnection(
//            //  $"Server={appSettings["SAPServer"]}; Database={appSettings["SAPDatabase"]}; " +
//            //  $"User Id={appSettings["SQLUser"]}; Password={appSettings["SQLPassword"]}; Trusted_Connection=False;"))
//            //{
//            //    connection.Open();//.ConfigureAwait(false);
//            //    SqlCommand command = new SqlCommand(GetWharehouseNameAndCode, connection);
//            //    // command.Parameters.AddWithValue("@ItemCode", ItemCode);



//            //    using (SqlDataReader reader = command.ExecuteReader())
//            //    {
//            //        while (reader.Read())
//            //        {

//            //            if (!reader.IsDBNull(0))
//            //            {
//            //                if (!reader.GetString(1).Equals("NE PAS UTILISER"))
//            //                {
//            //                    result.Add(reader.GetString(0), reader.GetString(1));
//            //                }

//            //            }


//            //        }
//            //    }
//            //}

//        }

//        public Decimal GetSumOnHand(Company EBSU, string itemCode)
//        {
//            try
//            {
//                string GetSumQtyByItemFromOITM = $"Select Sum(OnHand) FROM OITW Where ItemCode=\'{itemCode}\' GROUP BY ItemCode";

//                SAPbobsCOM.Recordset Rset = (Recordset)EBSU.GetBusinessObject(BoObjectTypes.BoRecordset);
//                Rset.DoQuery(GetSumQtyByItemFromOITM);

//                if (Rset.RecordCount == 0) return -1;

//                decimal result = decimal.Parse(Rset.Fields.Item(0).Value.ToString());
//                return result;
//            }
//            catch (Exception ex)
//            {
//                Logger.Log(ex.Message);
//                return -1;
//            }


//            //using (SqlConnection connection = new SqlConnection(
//            //    $"Server={appSettings["SAPServer"]}; Database={appSettings["SAPDatabase"]}; " +
//            //    $"User Id={appSettings["SQLUser"]}; Password={appSettings["SQLPassword"]}; Trusted_Connection=False;"))
//            //{
//            //    connection.Open();//.ConfigureAwait(false);
//            //    SqlCommand command = new SqlCommand(GetSumQtyByItemFromOITM, connection);
//            //    // command.Parameters.AddWithValue("@ItemCode", ItemCode);

//            //    command.Parameters.AddWithValue("@ItemCode", itemCode);

//            //    using (SqlDataReader reader = command.ExecuteReader())
//            //    {
//            //        while (reader.Read())
//            //        {

//            //            if (!reader.IsDBNull(0))
//            //            {
//            //                result = reader.GetDecimal(0);
//            //            }


//            //        }
//            //    }
//            //}

//        }

//        /*Lire table xcrossref Pour vérifier si le code de produit entré est une location. si c'est une location on retourne 
//         * le code produit qui lui est attribué */
//        public string CheckXCrossRefForItem(String ItemCode)
//        {

//            string CodeItem = "";
//            //using (SqlConnection connection = new SqlConnection(
//            //    $"Server={appSettings["TransactionServer"]}; Database={appSettings["TransactionDatabase"]}; " +
//            //    $"User Id={appSettings["SQLUser"]}; Password={appSettings["SQLPassword"]}; Trusted_Connection=False;"))
//            //{
//            //    connection.Open();//.ConfigureAwait(false);

//            SqlCommand command = new SqlCommand(GetSqlQuery("GetItemFromXCross"), ConnectionFactory.Instance.GetSqlConnection("TransactionDatabase"));
//            command.Parameters.AddWithValue("@CodeBarre", ItemCode);

//            using (SqlDataReader reader = command.ExecuteReader())
//            {

//                if (!reader.Read())
//                    return "";


//                CodeItem = reader["Composante"].ToString();


//                if (reader.Read())
//                    return "";


//            }
//            //}
//            return CodeItem;
//        }

//        /// <summary>
//        /// 
//        /// </summary>
//        /// <param name="scans"></param>
//        /// <returns>un boolean selon la reusite de l'operation</returns>
//        internal bool DeleteGivingEntries(List<Scan> scans)
//        {
//            //using (SqlConnection connection = new SqlConnection(
//            //        $"Server={appSettings["TransactionServer"]}; Database={appSettings["TransactionDatabase"]}; " +
//            //        $"User Id={appSettings["SQLUser"]}; Password={appSettings["SQLPassword"]}; Trusted_Connection=False;"))
//            //{
//            //connection.Open();

//            foreach (Scan s in scans)
//            {
//                SqlCommand command = new SqlCommand(GetSqlQuery("DeleteScan"), ConnectionFactory.Instance.GetSqlConnection("TransactionDatabase"));

//                command.Parameters.AddWithValue("@id", s.Id);
//                command.ExecuteNonQuery();
//            }
//            return true;
//            //}
//        }
//    }
//}
