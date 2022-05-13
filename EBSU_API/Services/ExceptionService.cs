using EBSU_API.Helpers;
using EBSUStandardLibrary.MDL.StockTransferEntities;
using System.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using EBSU_API.Services.Interface;
using EBSUStandardLibrary.Utilities;
using Microsoft.Data.SqlClient;

namespace EBSU_API.Services
{
    //public class ExceptionService:IExceptionService
    //{


    //    //select string
    //    private const string getAllExceptionQuery = "SELECT * FROM Exception_Table";
    //    private ExceptionService()
    //    {
    //    }
    //    public List<ExceptionErrorDTO> GetAllException()
    //    {
    //        List<ExceptionErrorDTO> exceptions = new List<ExceptionErrorDTO>();
    //        SqlCommand command = new SqlCommand(getAllExceptionQuery, ConnectionFactory.Instance.GetSqlConnection("DataWarehouseDatabase"));
    //        using (var reader = command.ExecuteReader())
    //        {
    //            while (reader.Read())
    //            {
    //                Console.WriteLine(reader.GetValue(0));
    //                ExceptionErrorDTO exception = new ExceptionErrorDTO(Convert.ToInt32(reader.GetValue(0)), Convert.ToDateTime(reader.GetValue(1)), reader.GetValue(2).ToString(), reader.GetValue(3).ToString(), reader.GetValue(4).ToString(), reader.GetValue(5).ToString(), reader.GetValue(6).ToString(), reader.GetValue(7).ToString());
    //                exceptions.Add(exception);
    //            }
    //        }
    //        return exceptions;
    //    }
    //    public bool AddNewException(ExceptionErrorDTO exception)
    //    {
    //        return Logger.LoggerSQL(ConnectionFactory.Instance.GetSqlConnection("DataWarehouseDatabase"), exception);
            
    //    }
    //}
}
