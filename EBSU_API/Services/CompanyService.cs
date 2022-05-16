using EBSU_API.Helpers;
using SAPbobsCOM;

namespace EBSU_API.Services
{
    public class CompanyService: Services.Interface.ICompanyService, IDisposable
    {
        private readonly Company _ebsu;
        private readonly ConnectionFactory _connectionFactory;
        private readonly CustomCompany _connectionCompany;
        public CompanyService(ConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
            _connectionCompany = connectionFactory.GetLooseCompany();
            _ebsu = _connectionCompany.company;
        }

        public Company GetCompany()
        {
            return _ebsu;
        }

        public void Dispose()
        {
            _connectionCompany.Dispose();
        }
    }
}
