using EBSUStandardLibrary.Utilities;
using Microsoft.Extensions.Configuration;
using SAPbobsCOM;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using EBSU_API.Models;
using EBSUStandardLibrary.Utilities.Helper;
using EBSUStandardLibrary;
using EBSUStandardLibrary.Models;
using EBSUStandardLibrary.Models.DataWareHouseModels;
using Microsoft.Data.SqlClient;

namespace EBSU_API.Helpers
{
    public class ConnectionFactory
    {
        //private Dictionary<string, SqlConnection> sqls= null;
        private readonly AppSettings AppSettings;
        private List<CustomCompany> compagnyUsed = null;

        public ConnectionFactory(AppSettings configuration)
        {
            AppSettings = configuration;

            ////OitmVM.DefaultLabel = AppSettings["ResourcesPaths:DefaultLabel"];
            ////OitmVM.ReadRoot = AppSettings["ResourcesPaths:Read:Root"];
            ////OitmVM.ReadItemPicturesPath = AppSettings["ResourcesPaths:Read:ItemPictures"];
            ////OitmVM.ReadLabelsSyntax = AppSettings["ResourcesPaths:Read:Labels:Syntax"];
            ////OitmVM.ReadLabelsPath = AppSettings["ResourcesPaths:Read:Labels:Path"];
            //sqls = new Dictionary<string, SqlConnection>()
            //    {
            //        {"Imported_WorkordersDB",
            //            new SqlConnection("Server=\"" + AppSettings["SQLServer"] + "\"; Database=\"" + AppSettings["Imported_WorkordersDB"] + "\"; User Id=\"" + AppSettings["SQLUser"] + "\"; Password=\"" + AppSettings["SQLPassword"] + "\"; Trusted_Connection=False; TrustServerCertificate=True; MultipleActiveResultSets=true;")},
            //        {"SAPDatabase",
            //            new SqlConnection("Server=\"" + AppSettings["SQLServer"] + "\"; Database=\"" + AppSettings["SAPDatabase"] + "\"; User Id=\"" + AppSettings["SQLUser"] + "\"; Password=\"" + AppSettings["SQLPassword"] + "\"; Trusted_Connection=False; TrustServerCertificate=True; MultipleActiveResultSets=true;")},
            //        {"CabDatabase",
            //        new SqlConnection("Server=\"" + AppSettings["SQLServer"] + "\"; Database=\"" + AppSettings["CabDatabase"] + "\"; User Id=\"" + AppSettings["SQLUser"] + "\"; Password=\"" + AppSettings["SQLPassword"] + "\"; Trusted_Connection=False; TrustServerCertificate=True; MultipleActiveResultSets=true;")},
            //        {"DeveloppementDB",
            //            new SqlConnection("Server=\"" + AppSettings["SQLServer"] + "\"; Database=\"" + AppSettings["DeveloppementDB"] + "\"; User Id=\"" + AppSettings["SQLUser"] + "\"; Password=\"" + AppSettings["SQLPassword"] + "\"; Trusted_Connection=False; TrustServerCertificate=True; MultipleActiveResultSets=true;")},
            //        {"DataWarehouseDatabase",
            //            new SqlConnection("Server=\"" + AppSettings["SQLServer"] + "\"; Database=\"" + AppSettings["DataWarehouseDatabase"] + "\"; User Id=\"" + AppSettings["SQLUser"] + "\"; Password=\"" + AppSettings["SQLPassword"] + "\"; Trusted_Connection=False; TrustServerCertificate=True; MultipleActiveResultSets=true;")},
            //        {"TransactionDatabase",
            //            new SqlConnection("Server=\"" + AppSettings["SQLServer"] + "\"; Database=\"" + AppSettings["TransactionDatabase"] + "\"; User Id=\"" + AppSettings["SQLUser"] + "\"; Password=\"" + AppSettings["SQLPassword"] + "\"; Trusted_Connection=False; TrustServerCertificate=True; MultipleActiveResultSets=true;")}
            //    };


            OpenConnection();
        }


        //public SqlConnection GetSqlConnection(string dbName)
        //{
        //    switch (dbName)
        //    {
        //        case "Imported_WorkordersDB":
        //            if (sqls["Imported_WorkordersDB"].State != System.Data.ConnectionState.Open)
        //                sqls["Imported_WorkordersDB"].Open();
        //            return sqls["Imported_WorkordersDB"];
        //        case "SAPDatabase":
        //            if (sqls["SAPDatabase"].State != System.Data.ConnectionState.Open)
        //                sqls["SAPDatabase"].Open();
        //            return sqls["SAPDatabase"];
        //        case "CabDatabase":
        //            if (sqls["CabDatabase"].State != System.Data.ConnectionState.Open)
        //                sqls["CabDatabase"].Open();
        //            return sqls["CabDatabase"];
        //        case "DeveloppementDB":
        //            if (sqls["DeveloppementDB"].State != System.Data.ConnectionState.Open)
        //                sqls["DeveloppementDB"].Open();
        //            return sqls["DeveloppementDB"];
        //        case "DataWarehouseDatabase":
        //            if (sqls["DataWarehouseDatabase"].State != System.Data.ConnectionState.Open)
        //                sqls["DataWarehouseDatabase"].Open();
        //            return sqls["DataWarehouseDatabase"];
        //        case "TransactionDatabase":
        //            if (sqls["TransactionDatabase"].State != System.Data.ConnectionState.Open)
        //                sqls["TransactionDatabase"].Open();
        //            return sqls["TransactionDatabase"];
        //        default:
        //            return null;
        //    }
        //}

       

        private void OpenConnection()
        {
            try
            {
                //Logger.Log("Opening Sql and Sap connection...");
                //string connectionString = "Server=\"" + AppSettings["SQLServer"] + "\"; Database=\"" + AppSettings["Imported_WorkordersDB"] + "\"; User Id=\"" + AppSettings["SQLUser"] + "\"; Password=\"" + AppSettings["SQLPassword"] + "\"; Trusted_Connection=False; MultipleActiveResultSets=true;";



                int i = 1;
                while(compagnyUsed == null || compagnyUsed.Count == 0)
                {
                    System.Threading.Thread.Sleep(2000);
                    Debug.WriteLine("Trying to open SAP connection. try #" + i);
                    CreateCompanyUseMap();
                }
                Console.Out.WriteLine("open Company ==");
                foreach (var c in compagnyUsed) Console.Out.WriteLine(" : "+c.userName);

                //foreach (var keyValuePair in sqls)
                //{
                //    keyValuePair.Value.Open();
                //}


            }
            catch (Exception ex)
            {
                string s = ex.Message;
                if (compagnyUsed != null && compagnyUsed.Count != 0) s += compagnyUsed[0].getCompany().company.GetLastErrorDescription();
                Logger.Log(s);
            }
        }

        //internal void OnShutDown()
        //{
        //    ////Logger.Log("Clossing connections...");


        //    foreach (var keyValuePair in sqls)
        //    {
        //        if (keyValuePair.Value.State == System.Data.ConnectionState.Open)
        //            keyValuePair.Value.Dispose();
        //    }
        //}

        private void OnApplicationExit(object sender, EventArgs e)
        {

        }



        private void CreateCompanyUseMap()
        {
            compagnyUsed = new List<CustomCompany>();
            var companyList = AppSettings.CompanyList;
            for (int i = 0; i< companyList.Length; i++)
            {
                Company comp = CreateCompany(userName: companyList[i]);
                if(comp.Connect()==0)
                    compagnyUsed.Add(new CustomCompany(comp, companyList[i], false));
                else
                    Logger.Log(comp.GetLastErrorDescription());
            }
            compagnyUsed.ForEach(x=>Debug.WriteLine(x.userName+" is in use"));
        }

        private Company CreateCompany(string userName)
        {
            return new Company
            {
                Server = AppSettings.SAPServer,
                DbServerType = SAPbobsCOM.BoDataServerTypes.dst_MSSQL2016,
                CompanyDB = AppSettings.SAPDatabase,
                UserName = userName,
                Password = AppSettings.APPPASS
            };
        }
        private int ticketId = 0;
        private int currentTicket = 1;
        public CustomCompany GetLooseCompany()
        {
            ticketId++;
            int myTicket = ticketId;
            string methodName = (new System.Diagnostics.StackTrace()).GetFrame(1).GetMethod().Name;
            Stopwatch stopwatch = new Stopwatch();

            stopwatch.Start();
            while (myTicket>currentTicket||compagnyUsed.All(x => x.isUsed))
            {
                System.Threading.Thread.Sleep(1000);
              
                //Console.Out.WriteLine(myTicket + " ; time passed == " + timePassed);
            }

            currentTicket++;

            CustomCompany cc = compagnyUsed.First(x => !x.isUsed).getCompany();

            stopwatch.Stop();
            var task = new Task(() => AddCompanyUsedData(Convert.ToInt32(stopwatch.ElapsedMilliseconds), cc.userName, methodName));
            task.Start();
            return cc;

            //compagnyUsed.returnCOMPAGNY();
        }

    
        public void AddCompanyUsedData(int timePassedMs, string companyUserName,string methodName)
        {
            using DWHContext context = new DWHContext();
                CompanyTimeDatum defaultModel = new CompanyTimeDatum()
            { MachineName = Environment.MachineName,Method=methodName, Version = Assembly.GetExecutingAssembly().GetName().Version?.ToString()!, Time = DateTime.Now, WaitTimeMs = timePassedMs, UserName = companyUserName , CompanyUsed = AppSettings.SAPDatabase };
            context.CompanyTimeData.Add(defaultModel);
            context.SaveChanges();
        }




    }

    public class CustomCompany : IDisposable
    {
        public Company company;
        public string userName;
        public bool isUsed;

        public CustomCompany(Company company, string userName, bool isUsed)
        {
            this.company = company;
            this.userName = userName;
            this.isUsed = isUsed;
        }

        public CustomCompany getCompany()
        {
            isUsed = true;
            return this;
        }

        public void Dispose()
        {
            Debug.WriteLine(userName + " got disposed ");
            isUsed = false;
        }
    }
}
