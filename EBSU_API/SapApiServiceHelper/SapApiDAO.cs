
using EBSU_API.Controllers;
using EBSU_API.Helpers;
using EBSUStandardLibrary;
using EBSUStandardLibrary.MDL.StockTransferEntities;
using Microsoft.Extensions.Configuration;
using SAPbobsCOM;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EBSU_API.SAPHelper
{
    public class SapApiDAO
    {
        private IConfigurationRoot appSettings { get; set; }
        //private SAPbobsCOM.Company EBSU;
        private SapApiDAO()
        {
            var configurationBuilder = new ConfigurationBuilder();
            var path = Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json");
            configurationBuilder.AddJsonFile(path, false);
            appSettings = configurationBuilder.Build();
        }
        private string SelectOITM = "Select oitm.ItemCode, oitm.ItemName, oitm.OnHand, oitm.ItmsGrpCod, oitm.NumInBuy, oitm.CntUnitMsr, oscn.Substitute, oitm.SuppCatNum "+
            "from [dbo].[OITM] oitm left Join [dbo].[OSCN] oscn on oitm.ItemCode = oscn.ItemCode Where oitm.FrozenFor = 'N'";
        private const string GetWharehouse = "SELECT * FROM OWHS where Inactive = 'N'";
        public static SapApiDAO Instance { get; } = new SapApiDAO();

        public bool SAPConnector()
        {
            ////EBSU = new Company
            ////{
            ////    Server = "sql01",
            ////    // language = SAPbobsCOM.BoSuppLangs.ln_French,
            ////    // UseTrusted = false,
            ////    DbServerType = SAPbobsCOM.BoDataServerTypes.dst_MSSQL2016,
            ////    CompanyDB = "EBSU_TEST9",
            ////    //UserName = "manager",
            ////    //Password = "demo"
            ////    UserName = "APP1",
            ////    Password = "ebsu226"
            ////    //   LicenseServer = "sql01"
            ////};
            //EBSU.Connect();
            //EBSU.GetLastErrorDescription();
            //if (EBSU.Connected)
            //{
            //    return true;
            //}
            //else 
            return false;
            ////SAPbobsCOM.Documents PuchaseOrder = (Documents)ConnectionFactory.Instance.GetSapCompany().GetBusinessObject(BoObjectTypes.oPurchaseOrders);
            ////Console.ReadKey();
        }
        /*------------------------- Those methods concern Achat automatise Application -------------------------*/

        //Purchase Order
        //public void InsertPurchaseOrderHeader(Company EBSU, string purchaseorder)
        //{

        //    SAPbobsCOM.Documents PurchaseOrder = (Documents)EBSU.GetBusinessObject(BoObjectTypes.oPurchaseOrders);



        //    PurchaseOrder.Add();
        //}
        //Return all lines
        public List<string> ListAllPurchaseOrder(Company EBSU)
        {
            var result = new List<String>();
            if (SAPConnector())
            {
                SAPbobsCOM.Recordset Rset = (Recordset)EBSU.GetBusinessObject(BoObjectTypes.BoRecordset);

                Rset.DoQuery("SELECT top (10) po.DocEntry,po.DocNum FROM [dbo].[OPOR] po where po.DocDate > '2020-05-01'");
                Rset.MoveFirst();
                while (!Rset.EoF)
                {
                    //Console.WriteLine(Rset.Fields.Item("DocEntry").ToString() + " DocNum:" + Rset.Fields.Item("DocNum").Value.ToString());
                    result.Add("DocEntry:" + Rset.Fields.Item("DocEntry").Value + " DocNum:" + Rset.Fields.Item("DocNum").Value);
                    //Fill PO List
                    Rset.MoveNext();

                };

            }

            //Return List Of PO
            return result;
        }
        // List all Lines From Purchase Order 
        public List<string> PurchaseOrderLinesById(Company EBSU, string purchaseOrderId)
        {
            var result = new List<String>();

            //Retreive the Po Using the ID
            SAPbobsCOM.Documents PurchaseOrder = GetPurchaseOrderByNumber(EBSU, purchaseOrderId);
            //instantiate RecordSet object
            SAPbobsCOM.Recordset Rset = (Recordset)EBSU.GetBusinessObject(BoObjectTypes.BoRecordset);
            ////Search by DocNum. query into sercordset

            //Rset.DoQuery("SELECT TOP (1) DocEntry, DocNum " +
            //                "FROM [EBSU_TEST9].[dbo].[OPOR] " +
            //                "where DocNum = " + PurchaseOrder.DocNum);
            ////display DocEntry. convert to string
            //Console.WriteLine("PO# : " + Rset.Fields.Item("DocEntry").Value.ToString());

            ////use field.value to search by DocEntry.  value needs to be cast as int
            //PurchaseOrder.GetByKey((int)Rset.Fields.Item("DocEntry").Value);
            //Console.WriteLine(PurchaseOrder.DocNum);
            //Console.WriteLine(PurchaseOrder.CreationDate);
            //Console.WriteLine(PurchaseOrder.Lines.LineNum);

            //get all rows from purchase order
            //String strDocEntry = Rset.Fields.Item("DocEntry").Value.ToString();
            //get rowCount
            Rset.DoQuery("SELECT count(pol.DocEntry) as rowCnt " +
                        " FROM [dbo].[POR1] pol " +
                        " Where pol.DocEntry = " + PurchaseOrder.DocEntry);

            //set variable to: value from query
            int rowCount = (int)Rset.Fields.Item("rowCnt").Value;

            //iterate lines with for loop  // CANNOT LOOP WITH CURSOR
            Rset.DoQuery("SELECT pol.* FROM [EBSU_TEST9].[dbo].[POR1] pol " +
                        " Where pol.DocEntry = " + PurchaseOrder.DocEntry);
            int t;
            for (t = 0; t < rowCount; t++)
            {

                //point to the right line
                PurchaseOrder.Lines.SetCurrentLine(t);
                //display
                result.Add("Line" + PurchaseOrder.Lines.LineNum + " | " +
                                    (string)PurchaseOrder.Lines.ItemCode + " | X:" +
                                    PurchaseOrder.Lines.Quantity.ToString() + " | " +
                                    (string)PurchaseOrder.Lines.ItemDescription + " | $:" +
                                    PurchaseOrder.Lines.Price.ToString());
                //Console.WriteLine();
                //Create an object  and assing the line attribute to the object attribute

                //Add the object the LinesOnject List

                //Fill List of lines Here
            };




            //return List of Lines Objects
            return result;
        }
        //public void UpdatePurchaseOrderHeaderByDocEntry() { }
        //public void DeletePurchaseOrderHearderByDocEntry() { }

        public SAPbobsCOM.Documents GetPurchaseOrderByNumber(Company EBSU, string number)
        {
            //Instantiate Purchase Order object
            SAPbobsCOM.Documents PurchaseOrder = (Documents)EBSU.GetBusinessObject(BoObjectTypes.oPurchaseOrders);

            //Instantiate Record set
            SAPbobsCOM.Recordset Rset = (Recordset)EBSU.GetBusinessObject(BoObjectTypes.BoRecordset);

            //GetDocEntry From Number
            Rset.DoQuery("SELECT TOP (1) DocEntry, DocNum " +
                                  "FROM [EBSU_TEST9].[dbo].[OPOR] " +
                                  "where DocNum = " + number);
            //display DocEntry. convert to string
            Console.WriteLine("PO# : " + Rset.Fields.Item("DocEntry").Value.ToString());

            //use field.value to search by DocEntry.  value needs to be cast as int
            PurchaseOrder.GetByKey((int)Rset.Fields.Item("DocEntry").Value);

            return PurchaseOrder;
        }


        /*-------------------------Those methods concern The transfer Application-----------------------------*/
        public string InsertStockTransfer(Company EBSU, WTR1_StockTransferLine stockTransferObj)
        {
            bool isInserted = false;
            var transNum = "Error";

            SAPbobsCOM.StockTransfer StockTransfer = (SAPbobsCOM.StockTransfer)EBSU.GetBusinessObject(BoObjectTypes.oStockTransfer);
            StockTransfer.ToWarehouse = stockTransferObj.WharehouseCode;
            StockTransfer.FromWarehouse = stockTransferObj.FromWharehouse;
            StockTransfer.Comments = stockTransferObj.FullName ;
            //Console.WriteLine(Int32.Parse("123" + StockTransfer.DocNum.ToString()));
            foreach (Item item in stockTransferObj.Lines)
            {
                StockTransfer.Lines.ItemCode = item.ItemCode;
                StockTransfer.Lines.InventoryQuantity = (double)item.QuantityToSend;
                StockTransfer.Lines.ItemDescription = item.ItemName;
                StockTransfer.Reference2 = stockTransferObj.reference2;
                StockTransfer.Lines.Add();
            }

            if (StockTransfer.Add() == 0)
            {
                isInserted = true;
                transNum = stockTransferObj.reference2;
            

            }
            Console.WriteLine(EBSU.GetLastErrorDescription());
            return transNum;



        }
    
        //GetQuantity OnHand For An item from OITM

        public List<Item> GetAllItems(Company EBSU)
        {
            var result = new List<Item>();

            //Instantiate Purchase Order object
            //SAPbobsCOM.Items PurchaseOrder = (Items)ConnectionFactory.Instance.GetSapCompany().GetBusinessObject(BoObjectTypes.oItems);

            //Instantiate Record set


            //List<Item> items = new List<Item>();

            //ConnectionFactory.Instance.OpenSqlAsync();
            //ConnectionFactory.Instance.ChangeSqlDataBase(appSettings["SAPDatabase"]);
            //using (SqlCommand command = new SqlCommand(SelectOITM, ConnectionFactory.Instance.GetSqlConnection()))
            //{
            //    var reader = await command.ExecuteReaderAsync();
            //    while (await reader.ReadAsync())
            //    {
            //        //var ItemCode = reader.GetString(0);
            //        //var ItemName = reader.GetString(1);
            //        //var OnHand = (double)reader.GetDecimal(2);
            //        //var ItemGroups = reader.GetInt16(3).ToString();
            //        //var NumInBuy = (double)reader.GetDecimal(4);
            //        //var CntUnitMsr = reader.GetString(5);
            //        //var OCN_substitute = reader.GetString(6);
            //        //var supplierCategoryNumber = reader.GetString(7);
            //       items.Add(new Item
            //        {
            //            ItemCode = reader.GetString(0),
            //            ItemName = reader.GetString(1),
            //            OnHand = (double)reader.GetDecimal(2),
            //            ItemGroups = reader.GetInt16(3).ToString(),
            //            NumInBuy = (double)reader.GetDecimal(4),
            //            CntUnitMsr = (reader.IsDBNull(5)) ? "" : reader.GetString(5),
            //            OCN_substitute = reader.GetString(6),
            //            supplierCategoryNumber = (reader.IsDBNull(7)) ? "" : reader.GetString(7)

            //        });
            //    }
            //}
            //return items;




            SAPbobsCOM.Recordset Rset = (Recordset)EBSU.GetBusinessObject(BoObjectTypes.BoRecordset);

            Rset.DoQuery(SelectOITM);
            if (result.Count == 0)
            {
                while (!Rset.EoF)
                {
                    result.Add(new Item
                    {
                        ItemCode = Rset.Fields.Item("ItemCode").Value.ToString(),
                        ItemName = Rset.Fields.Item("ItemName").Value.ToString(),
                        OnHand = (double)Rset.Fields.Item("OnHand").Value,
                        ItemGroups = Rset.Fields.Item("ItmsGrpCod").Value.ToString(),
                        //NumIncnt = (double)Rset.Fields.Item("NumInCnt").Value,
                        NumInBuy = (double)Rset.Fields.Item("NumInBuy").Value,
                        CntUnitMsr = Rset.Fields.Item("CntUnitMsr").Value.ToString(),
                        //WharehouseCode = Rset.Fields.Item("WhsCode").Value.ToString()
                        supplierCategoryNumber = Rset.Fields.Item("SuppCatNum").Value.ToString(),
                        OCN_substitute = Rset.Fields.Item("Substitute").Value.ToString()

                    });
                    Rset.MoveNext();
                }
            }



            return result;
        }
        public double GetQuantityOnHandByWhsCodeAndItemCode(Company EBSU, string whsCode, string itemCode)
        {
            var OnHand = 0.0;

            SAPbobsCOM.Recordset Rset = (Recordset)EBSU.GetBusinessObject(BoObjectTypes.BoRecordset);


            if ((itemCode != null || itemCode != "") && (whsCode != null || whsCode != ""))
            {
                Rset.DoQuery("select OnHand from [dbo].[OITW] Where ItemCode ='" + itemCode + "' And WhsCode = '" + whsCode + "'");
                OnHand = (double)Rset.Fields.Item("OnHand").Value;
            }
            else OnHand = 0;



            return OnHand;
        }
        //public bool InsertLinesByStockTranferId(Company EBSU, int DocNum, int qtyToTransfer, string ItemCode)
        //{

        //    //if (GetStockTransferDocNum(DocNum) != null && GetStockTransferDocNum(DocNum).DocumentStatus.Equals("O"))
        //    //{
        //    //GetStockTransferDocNum(DocNum).Lines.WarehouseCode = WhsCode;
        //    GetStockTransferDocNum(EBSU, DocNum).Lines.ItemCode = ItemCode;
        //    GetStockTransferDocNum(EBSU, DocNum).Lines.ItemDescription = ItemCode;
        //    //GetStockTransferDocNum(DocNum).Lines.Quantity = qtyToTransfer;
        //    GetStockTransferDocNum(EBSU, DocNum).Lines.InventoryQuantity = qtyToTransfer;
        //    GetStockTransferDocNum(EBSU, DocNum).Lines.WarehouseCode = "3USU";
        //    GetStockTransferDocNum(EBSU, DocNum).Lines.FromWarehouseCode = "2USL";
                                   
        //    GetStockTransferDocNum(EBSU, DocNum).Lines.Add();
        //    return true;
        //    //}
        //    //return false;
        //}
        //public SAPbobsCOM.StockTransfer GetStockTransferDocNum(Company EBSU, int DocNum)
        //{
        //    //Instantiate StockTransfer object
        //    SAPbobsCOM.StockTransfer StockTransfer = (SAPbobsCOM.StockTransfer)EBSU.GetBusinessObject(BoObjectTypes.oStockTransfer);


        //    //Instantiate Record set
        //    SAPbobsCOM.Recordset Rset = (Recordset)EBSU.GetBusinessObject(BoObjectTypes.BoRecordset);

        //    //GetDocEntry From Number
        //    Rset.DoQuery("SELECT TOP (1) DocEntry, DocNum " +
        //                          "FROM [EBSU_TEST9].[dbo].[OWTR] " +
        //                          "where DocNum = " + DocNum);
        //    //display DocEntry. convert to string
        //    Console.WriteLine("PO# : " + Rset.Fields.Item("DocEntry").Value.ToString());

        //    //use field.value to search by DocEntry.  value needs to be cast as int
        //    StockTransfer.GetByKey((int)Rset.Fields.Item("DocEntry").Value);

        //    return StockTransfer;
        //}

        //public void ListAllStockTransfer()
        //{

        //}
        //public void UpdateStockTransfer() { }
        //public void DeleteStockTransfer() { }

        ////Concerne OITM
        //public List<string> GetOITM()
        //{
        //    return null;
        //}
        
    }
}
