using EBSUStandardLibrary.Models;

namespace EBSU_API.Models
{
    public class AppSettings:SharedSettings
    {
        public string SAPServer { get; set; } = null!;
        public string[] CompanyList { get; set; } = null!;
        public string APPPASS { get; set; } = null!;
        public string SAPDatabase { get; set; } = null!;
    }
}
