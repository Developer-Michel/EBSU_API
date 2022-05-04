
using EBSU_API.Helpers;
using EBSUStandardLibrary;
using EBSUStandardLibrary.Utilities;
using Microsoft.Extensions.Configuration;
using SAPbobsCOM;
using System;
using System.Collections.Generic;
using System.IO;
using EBSU_API.Services.Interface;

namespace EBSU_API.Services
{
    public class ConversionService:IConversionService
    {
        private List<ConversionInfo> conversionInfos = new List<ConversionInfo>();

        //connection string
        private const string ConversionConnectionString = "Server=sql01.ebsu.ca; Database=ebsu2; User Id=userEBSU1; Password=ykofl!exc$01; Trusted_Connection=False;";

        //select string
        private const string GetAllConversion = "SELECT ItemCode, U_EBSU_MFG_QTY_PAR_PALETTE FROM OITM";
        private const string GetPaletteDefaultQtes = "SELECT ItemCode, U_EBSU_MFG_QTY_PAR_PALETTE FROM OITM";

        private ConversionService()
        {
        }

        public static ConversionService Instance { get; } = new ConversionService();

        public List<ConversionInfo> GetConversionInfos(Company EBSU)
        {
            GetConversionInfosFromSQL(EBSU);
            return conversionInfos;
        }

        private void GetConversionInfosFromSQL(Company EBSU)
        {
            conversionInfos = new List<ConversionInfo>();

            try
            {
                SAPbobsCOM.Recordset Rset = (Recordset)EBSU.GetBusinessObject(BoObjectTypes.BoRecordset);
                Rset.DoQuery(GetAllConversion);
                Rset.MoveFirst();
                while (!Rset.EoF)
                {
                    if (Rset.Fields.Item(0).Value.ToString().ToUpper() != "NULL")
                        conversionInfos.Add(new ConversionInfo(
                            (Rset.Fields.Item(0).Value.ToString().ToUpper() != "NULL") ? Rset.Fields.Item(0).Value.ToString() : "",
                            1,
                            (Rset.Fields.Item(1).Value.ToString().ToUpper() != "NULL") ? decimal.Parse(Rset.Fields.Item(1).Value.ToString()) : (decimal)1,
                            'M'
                        ));
                    Rset.MoveNext();
                };
            }
            catch (Exception ex)
            {
                Logger.Log(ex.Message);
            }


            //using (SqlConnection connection = new SqlConnection(ConversionConnectionString))
            //using (SqlConnection connection = new SqlConnection(
            //    $"Server={appSettings["SAPServer"]}; Database={appSettings["SAPDatabase"]}; " +
            //    $"User Id={appSettings["SQLUser"]}; Password={appSettings["SQLPassword"]}; Trusted_Connection=False;"))
            //{
            //    await connection.OpenAsync().ConfigureAwait(false);
            //    SqlCommand command = new SqlCommand(GetAllConversion, connection);
            //    using (SqlDataReader reader = await command.ExecuteReaderAsync().ConfigureAwait(false))
            //    {
            //        while (await reader.ReadAsync())
            //        {
            //            if (!reader.IsDBNull(0))
            //                conversionInfos.Add(new ConversionInfo(
            //                    (!reader.IsDBNull(0)) ? reader.GetString(0) : "",
            //                    1,
            //                    (!reader.IsDBNull(1)) ? reader.GetInt16(1) : (decimal)1,
            //                    'M'
            //                ));
            //        }
            //    }
            //}
        }

        public decimal GetPaletteDefault(Company EBSU, string itemCode)
        {
            decimal result = 0;
            string GetPaletteDefaultQte = $"SELECT c FROM OITM WHERE ItemCode = \'{itemCode}\'";

            try
            {
                SAPbobsCOM.Recordset Rset = (Recordset)EBSU.GetBusinessObject(BoObjectTypes.BoRecordset);
                Rset.DoQuery(GetPaletteDefaultQte);
                Rset.MoveFirst();

                result = decimal.Parse(Rset.Fields.Item(0).Value.ToString());
            }
            catch (Exception ex)
            {
                Logger.Log(ex.Message);
            }
            return result;


            //using (SqlConnection connection = new SqlConnection(ConversionConnectionString))
            //using (SqlConnection connection = new SqlConnection(
            //    $"Server={appSettings["SAPServer"]}; Database={appSettings["SAPDatabase"]}; " +
            //    $"User Id={appSettings["SQLUser"]}; Password={appSettings["SQLPassword"]}; Trusted_Connection=False;"))
            //{
            //    await connection.OpenAsync().ConfigureAwait(false);
            //    SqlCommand command = new SqlCommand(GetPaletteDefaultQte, connection);
            //    command.Parameters.AddWithValue("@itemCode", itemCode);
            //    var reader = await command.ExecuteReaderAsync().ConfigureAwait(false);

            //    decimal result = 0;
            //    while (await reader.ReadAsync())
            //    {
            //        result = reader.IsDBNull(0) ? -1 : reader.GetInt16(0);
            //    }

            //    return result;
            //}
        }

        public Dictionary<string, int> GetPaletteDefaults(Company EBSU)
        {
            Dictionary<string, int> result = new Dictionary<string, int>();

            try
            {
                SAPbobsCOM.Recordset Rset = (Recordset)EBSU.GetBusinessObject(BoObjectTypes.BoRecordset);
                Rset.DoQuery(GetPaletteDefaultQtes);
                Rset.MoveFirst();
                while (!Rset.EoF)
                {
                    if (Rset.Fields.Item(1).Value.ToString().ToUpper() != "NULL" || Rset.Fields.Item(0).Value.ToString().ToUpper() != "NULL")
                        result.Add(Rset.Fields.Item(0).Value.ToString(), int.Parse(Rset.Fields.Item(1).Value.ToString()));
                    Rset.MoveNext();
                };
            }
            catch (Exception ex)
            {
                Logger.Log(ex.Message);
            }
            return result;

            //using (SqlConnection connection = new SqlConnection(ConversionConnectionString))
            //using (SqlConnection connection = new SqlConnection(
            //    $"Server={appSettings["SAPServer"]}; Database={appSettings["SAPDatabase"]}; " +
            //    $"User Id={appSettings["SQLUser"]}; Password={appSettings["SQLPassword"]}; Trusted_Connection=False;"))
            //{
            //    await connection.OpenAsync().ConfigureAwait(false);
            //    SqlCommand command = new SqlCommand(GetPaletteDefaultQtes, connection);

            //    Dictionary<string, int> result = new Dictionary<string, int>();
            //    using (var reader = await command.ExecuteReaderAsync().ConfigureAwait(false))
            //    {
            //        while (await reader.ReadAsync())
            //        {
            //            result.Add(
            //                (reader.IsDBNull(0)) ? "" : reader.GetString(0),
            //                (reader.IsDBNull(1) || reader.GetInt16(1) == 0) ? -1 : reader.GetInt16(1));
            //        }
            //    }

            //    return result;
            //}
        }
    }
}
