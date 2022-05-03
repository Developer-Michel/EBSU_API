using EBSUStandardLibrary.Utilities;
using Microsoft.Extensions.Configuration;
using SAPbobsCOM;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using EBSU_API.Models;
using EBSU_API.Models.DataWareHouseModels;
using EBSUStandardLibrary.Utilities.Helper;
using EBSUStandardLibrary;

namespace EBSU_API.Helpers
{
    public class ConnectionFactory
    {
        private static ConnectionFactory INSTANCE = null;
        private Dictionary<string, SqlConnection> sqls;
        public IConfigurationRoot appSettings { get; set; }

        ConnectionFactory()
        {
            var configurationBuilder = new ConfigurationBuilder();
            var path = Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json");
            configurationBuilder.AddJsonFile(path, false);
            appSettings = configurationBuilder.Build();

            // Set the static fields of OitmVM
            OitmVM.DefaultLabel = appSettings["ResourcesPaths:DefaultLabel"];

            OitmVM.ReadRoot = appSettings["ResourcesPaths:Read:Root"];
            OitmVM.ReadItemPicturesPath = appSettings["ResourcesPaths:Read:ItemPictures"];
            OitmVM.ReadLabelsSyntax = appSettings["ResourcesPaths:Read:Labels:Syntax"];
            OitmVM.ReadLabelsPath = appSettings["ResourcesPaths:Read:Labels:Path"];

            OpenConnection();
        }

        public static ConnectionFactory Instance
        {
            get
            {
                if (INSTANCE == null)
                    INSTANCE = new ConnectionFactory();
                return INSTANCE;
            }
        }


        public SqlConnection GetSqlConnection(string dbName)
        {
            switch (dbName)
            {
                case "Imported_WorkordersDB":
                    if (sqls["Imported_WorkordersDB"].State != System.Data.ConnectionState.Open)
                        sqls["Imported_WorkordersDB"].Open();
                    return sqls["Imported_WorkordersDB"];
                case "SAPDatabase":
                    if (sqls["SAPDatabase"].State != System.Data.ConnectionState.Open)
                        sqls["SAPDatabase"].Open();
                    return sqls["SAPDatabase"];
                case "CabDatabase":
                    if (sqls["CabDatabase"].State != System.Data.ConnectionState.Open)
                        sqls["CabDatabase"].Open();
                    return sqls["CabDatabase"];
                case "DeveloppementDB":
                    if (sqls["DeveloppementDB"].State != System.Data.ConnectionState.Open)
                        sqls["DeveloppementDB"].Open();
                    return sqls["DeveloppementDB"];
                case "DataWarehouseDatabase":
                    if (sqls["DataWarehouseDatabase"].State != System.Data.ConnectionState.Open)
                        sqls["DataWarehouseDatabase"].Open();
                    return sqls["DataWarehouseDatabase"];
                case "TransactionDatabase":
                    if (sqls["TransactionDatabase"].State != System.Data.ConnectionState.Open)
                        sqls["TransactionDatabase"].Open();
                    return sqls["TransactionDatabase"];
                default:
                    return null;
            }
        }

       

        private bool OpenConnection()
        {
            try
            {
                //Logger.Log("Opening Sql and Sap connection...");
                string connectionString = "Server=\"" + appSettings["SQLServer"] + "\"; Database=\"" + appSettings["Imported_WorkordersDB"] + "\"; User Id=\"" + appSettings["SQLUser"] + "\"; Password=\"" + appSettings["SQLPassword"] + "\"; Trusted_Connection=False; MultipleActiveResultSets=true;";

                sqls = new Dictionary<string, SqlConnection>()
                {
                    {"Imported_WorkordersDB", 
                        new SqlConnection("Server=\"" + appSettings["SQLServer"] + "\"; Database=\"" + appSettings["Imported_WorkordersDB"] + "\"; User Id=\"" + appSettings["SQLUser"] + "\"; Password=\"" + appSettings["SQLPassword"] + "\"; Trusted_Connection=False; MultipleActiveResultSets=true;")},
                    {"SAPDatabase", 
                        new SqlConnection("Server=\"" + appSettings["SQLServer"] + "\"; Database=\"" + appSettings["SAPDatabase"] + "\"; User Id=\"" + appSettings["SQLUser"] + "\"; Password=\"" + appSettings["SQLPassword"] + "\"; Trusted_Connection=False; MultipleActiveResultSets=true;")},
                    {"CabDatabase",
                    new SqlConnection("Server=\"" + appSettings["SQLServer"] + "\"; Database=\"" + appSettings["CabDatabase"] + "\"; User Id=\"" + appSettings["SQLUser"] + "\"; Password=\"" + appSettings["SQLPassword"] + "\"; Trusted_Connection=False; MultipleActiveResultSets=true;")},
                    {"DeveloppementDB",
                        new SqlConnection("Server=\"" + appSettings["SQLServer"] + "\"; Database=\"" + appSettings["DeveloppementDB"] + "\"; User Id=\"" + appSettings["SQLUser"] + "\"; Password=\"" + appSettings["SQLPassword"] + "\"; Trusted_Connection=False; MultipleActiveResultSets=true;")},
                    {"DataWarehouseDatabase",
                        new SqlConnection("Server=\"" + appSettings["SQLServer"] + "\"; Database=\"" + appSettings["DataWarehouseDatabase"] + "\"; User Id=\"" + appSettings["SQLUser"] + "\"; Password=\"" + appSettings["SQLPassword"] + "\"; Trusted_Connection=False; MultipleActiveResultSets=true;")},
                    {"TransactionDatabase",
                        new SqlConnection("Server=\"" + appSettings["SQLServer"] + "\"; Database=\"" + appSettings["TransactionDatabase"] + "\"; User Id=\"" + appSettings["SQLUser"] + "\"; Password=\"" + appSettings["SQLPassword"] + "\"; Trusted_Connection=False; MultipleActiveResultSets=true;")}
                };

                int i = 1;
                while(compagnyUsed == null || compagnyUsed.Count == 0)
                {
                    System.Threading.Thread.Sleep(2000);
                    Debug.WriteLine("Trying to open SAP connection. try #" + i);
                    CreateCompanyUseMap();
                }
                Console.Out.WriteLine("open Company ==");
                foreach (var c in compagnyUsed) Console.Out.WriteLine(" : "+c.userName);

                foreach (var keyValuePair in sqls)
                {
                    keyValuePair.Value.Open();
                }


                return true;
            }
            catch (Exception ex)
            {
                string s = ex.Message;
                if (compagnyUsed != null && compagnyUsed.Count != 0) s += compagnyUsed[0].getCompany().company.GetLastErrorDescription();
                Logger.Log(s);
                return false;
            }
        }

        internal void OnShutDown()
        {
            ////Logger.Log("Clossing connections...");


            foreach (var keyValuePair in sqls)
            {
                if (keyValuePair.Value.State == System.Data.ConnectionState.Open)
                    keyValuePair.Value.Dispose();
            }
        }

        private void OnApplicationExit(object sender, EventArgs e)
        {

        }


        private List<CustomCompany> compagnyUsed;
        private void CreateCompanyUseMap()
        {
            compagnyUsed = new List<CustomCompany>();
            var section = appSettings.GetSection("CompanyList");
            var companyList = section.Get<string[]>();
            for (int i = 1; i< companyList.Length; i++)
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
                Server = appSettings["SAPServer"],
                DbServerType = SAPbobsCOM.BoDataServerTypes.dst_MSSQL2016,
                CompanyDB = appSettings["SAPDatabase"],
                UserName = userName,
                Password = appSettings["APPPASS"]
            };
        }
        private static int ticketId = 0;
        private static int currentTicket = 1;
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

            CustomCompany cc = compagnyUsed.FirstOrDefault(x => !x.isUsed).getCompany();
            stopwatch.Stop();
            var task = new Task(() => AddCompanyUsedData(Convert.ToInt32(stopwatch.ElapsedMilliseconds), cc.userName, methodName));
            task.Start();
            return cc;

            //compagnyUsed.returnCOMPAGNY();
        }

    
        public void AddCompanyUsedData(int timePassedMs, string companyUserName,string methodName)
        {
            using DWHContext context = new DWHContext();
        CompanyTimeData defaultModel = new CompanyTimeData()
            { MachineName = Environment.MachineName,Method=methodName, Version = "1.0.0", Time = DateTime.Now, WaitTimeMs = timePassedMs, UserName = companyUserName , CompanyUsed = appSettings["SAPDatabase"] };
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
            isUsed = false;
        }
    }
}
