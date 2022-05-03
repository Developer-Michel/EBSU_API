using EBSUStandardLibrary.AchatAutmatiseDML;
using EBSUStandardLibrary.AchatAutmatiseMDL;
using SAPbobsCOM;

namespace EBSU_API.Services.Interface
{
    public interface ISAPAchatAutomatiseSerivce
    {
        bool InsertPoInfo(Company EBSU, Transaction_PO_Header tph);
        void InsertPoDetail(Company EBSU, Transaction_PO_Detail tpd);
        Task<IList<Categorie>> RetournerListeCategorie(Company EBSU);
    }
}
