using EBSUStandardLibrary.MDL.SapModel;
using SAPbobsCOM;

namespace EBSU_API.Services.SapDocServices.DocLinesServices.Interface
{
    public interface IPackageService
    {
        //void AddPackagesToDocFromOriginDoc(Documents doc, Documents orignalDocuments);
        void AddPackagesToDraft(Documents orignalDocuments, Documents draftDoc, DocumentModel lines);
    }
}
