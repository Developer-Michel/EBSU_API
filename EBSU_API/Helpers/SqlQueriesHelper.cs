using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;

namespace EBSU_API.Helpers
{
    public class SqlQueriesHelper
    {
        private IConfigurationRoot SqlQueries { get; }
        private static SqlQueriesHelper INSTANCE = null;
        public static SqlQueriesHelper Instance
        {
            get
            {
                if (INSTANCE == null)
                    INSTANCE = new SqlQueriesHelper();
                return INSTANCE;
            }
        }

        public SqlQueriesHelper()
        {
            var configurationBuilder = new ConfigurationBuilder();
            var path = Path.Combine(Directory.GetCurrentDirectory(), "sqlQueries.json");
            configurationBuilder.AddJsonFile(path, false);
            SqlQueries = configurationBuilder.Build();
        }

        public string GetSqlQuery(ServiceChoice serviceChoice, string name)
        {
            return SqlQueries[$"{serviceChoice}:{name}"];
        }
    }
    public enum ServiceChoice
    {
        TransferAndroidService,
        ItemService
    }
}
