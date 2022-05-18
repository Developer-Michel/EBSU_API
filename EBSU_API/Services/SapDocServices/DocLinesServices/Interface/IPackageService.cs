using SAPbobsCOM;

namespace EBSU_API.Services.SapDocServices.DocLinesServices.Interface
{
    public interface IPackageService
    {
        void AddPackagesToDocFromOriginDoc(Documents doc, Documents orignalDocuments);
    }
}
