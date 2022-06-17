//using EBSU_API.Helpers;
//using EBSUStandardLibrary.MDL.HistoryEntities;
//using EBSUStandardLibrary.Utilities;
//using Newtonsoft.Json;
//using SAPbobsCOM;
//using System;
//using System.Collections.Generic;
//using System.Data.SqlClient;
//using System.Globalization;
//using EBSU_API.Services.Interface;
//using Microsoft.Data.SqlClient;

//namespace EBSU_API.Services
//{
//    public class HistoryService:IHistoryService
//    {
//        private readonly ConnectionFactory _connectionFactory;

//        public HistoryService(ConnectionFactory connectionFactory)
//        {
//            _connectionFactory = connectionFactory;
//        }

//        //public object GetHistoryWithFilter(string filters)
//        //{
//        //    List<HistoryLineDTO> exceptions = new List<HistoryLineDTO>();
//        //    SqlCommand command = new SqlCommand(ConstructQuery(filters), _connectionFactory.GetSqlConnection("DataWarehouseDatabase"));
//        //    using (var reader = command.ExecuteReader())
//        //    {
//        //        while (reader.Read())
//        //        {
//        //            Console.WriteLine(reader.GetValue(0));
//        //            HistoryLineDTO line = new HistoryLineDTO();
//        //            //BASE_REF
//        //            line.BASE_REF = Convert.ToInt32(reader.GetString(0));
//        //            //DocDate
//        //            line.DocDate = DateTime.ParseExact(reader.GetString(1), "yyyy-MM-dd HHmm",
//        //                               System.Globalization.CultureInfo.InvariantCulture);
//        //            //Whs
//        //            string[] fromToWhs = reader.GetString(2).Split(" - ");
//        //            switch (fromToWhs.Length)
//        //            {
//        //                case 1:
//        //                    //DestinationWhs
//        //                    line.DestinationWhs = fromToWhs[0];
//        //                    break;
//        //                case 2:
//        //                    fromToWhs[0] = fromToWhs[0].Split("From: ")[1];
//        //                    fromToWhs[1] = fromToWhs[1].Split("To: ")[1];
//        //                    //OriginWhs
//        //                    line.OriginWhs = fromToWhs[0];
//        //                    //DestinationWhs
//        //                    line.DestinationWhs = fromToWhs[1];
//        //                    break;
//        //            }
//        //            //Bin
//        //            string[] fromToBin = reader.GetString(3).Split(" - ");
//        //            switch (fromToWhs.Length)
//        //            {
//        //                case 1:
//        //                    //DestinationBin
//        //                    line.DestinationBin = fromToBin[0];
//        //                    break;
//        //                case 2:
//        //                    fromToBin[0] = fromToBin[0].Split("From: ")[1];
//        //                    fromToBin[1] = fromToBin[1].Split("To: ")[1];
//        //                    //OriginBin
//        //                    line.OriginBin = fromToBin[0];
//        //                    //DestinationBin
//        //                    line.DestinationBin = fromToBin[1];
//        //                    break;
//        //            }

//        //            //TransType
//        //            line.TransType = (!reader.IsDBNull(4)) ? reader.GetString(4) : "";
//        //            //U_Ref
//        //            line.U_Ref = (!reader.IsDBNull(5) && reader.GetString(5).Contains("User:")) ? reader.GetString(5).Split("User:")[1] : "";
//        //            //ItemCode
//        //            line.ItemCode = reader.GetString(6);
//        //            //Quantity
//        //            line.Quantity = Convert.ToDouble(reader.GetValue(7));

//        //            exceptions.Add(line);
//        //        }
//        //    }
//        //    return exceptions;
//        //}

//        internal string ConstructQuery(string filters)
//        {
//            string historyQueryStart = "SELECT BASE_REF, [CreateDateTime], FrToWHS, FrToBIN, [DocType], comment, ItemCode, EffectQty "
//                                + "FROM[EBSU_Data_Warehouse].[dbo].[whsTransactions] "
//                                + "where TransType in (20,59,60,67,10000071) "
//                                + "and DATEDIFF(day, CreateDate, GETDATE()) between 0 and ";
//            string historyQueryEnd = "order by CreateDate desc, CreateTime desc";

//            Dictionary<string, string> filterDict = JsonConvert.DeserializeObject<Dictionary<string, string>>(filters);

//            string query = historyQueryStart;

//            if (filterDict.ContainsKey("ReserchDays"))
//            {
//                query = query + filterDict["ReserchDays"] + " ";
//                filterDict.Remove("ReserchDays");
//            }
//            else query = query + "30 ";

//            foreach (KeyValuePair<string, string> x in filterDict)
//            {
//                switch (x.Key)
//                {
//                    case "FrToBIN":
//                        query = query + $"and {x.Key} like '%{x.Value.ToUpper()}%' ";
//                        break;
//                    case "U_Reference":
//                        query = query + $"and {x.Key} like '%{x.Value.ToUpper()}%' ";
//                        break;
//                    default:
//                        query = query + $"and {x.Key} = '{x.Value.ToUpper()}' ";
//                        break;
//                }
//            }
//            query = query + historyQueryEnd;

//            return query;
//        }
//    }
//}
