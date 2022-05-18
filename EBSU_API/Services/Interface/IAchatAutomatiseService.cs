using EBSUStandardLibrary;
using EBSUStandardLibrary.AchatAutmatiseDML;
using EBSUStandardLibrary.AchatAutmatiseMDL;
using SAPbobsCOM;

namespace EBSU_API.Services.Interface
{
    public interface IAchatAutomatiseService
    {
        bool InsertPoInfo(Company EBSU, Transaction_PO_Header tph);
        Task<IList<Categorie>> RetournerListeCategorie(Company EBSU);
        void InsertNouveauOngletToSQL(Onglet onglet);
        void InsertNouveauOngletToJSON(string ongletName);
        Task SaveOngletsListAsync(List<Onglet> onglets);
        bool InsertPO(Company EBSU, Transaction_PO_Header tph);
        int GetPurchaseOrderDocEntryNumberByReferenceNumber(Company EBSU, string NumAtCard);
        bool InsertPoHeader(Company EBSU, Transaction_PO_Header tph, string reference);
        bool InsertPoDetail(Company EBSU, Transaction_PO_Detail tpd);
        bool UpdatePoHeader(Company EBSU, Transaction_PO_Header tph);
        bool UpdatePoDetail(Company EBSU, Transaction_PO_Detail tpd);
        string GetCardCodeByCardName(Company EBSU, String CardName);
        IList<Onglet> RetournerListeOnglets();
        List<Inventaire> RetournerListeInventaire();
        Task<List<Inventaire>> RetournerListeInventaireAsync();
        Task<IList<Categorie>> RetournerListeCategorie();
        Onglet VerifierSiOngletExiste(Onglet onglet);
        void AjouterOngletIdDansCategories();
        Task<IList<BOM>> RetournerListeDocument(string documentNumber);
        IList<OWHS_Wharehouse> RetournerListeOWHS_Wharehouses(Company EBSU);
        IList<OCRN_Currency> RetournerListeOCRN_Devises(Company EBSU);
        IList<OLNG_Language> RetournerListeOLNG_Languages(Company EBSU);
        IList<OCTG_PaymentTerm> RetournerListeOCTG_PaymentTerms(Company EBSU);
        IList<OSHP_TransportMethod> RetournerListeOSHP_TransportMethod(Company EBSU);
        Decimal RetournerDernierPrixAchat(String CardCode, String ItemCode);
        string GetLastReferenceFromSAPOPOR(Company EBSU);
        string GetLastReferenceNumber(Company EBSU);
        string SetPoReferenceNumberToSendToDatabase(Company EBSU, string UserReference);
        int ReturnReferenceNumberIncrementedToUser(Company EBSU);
        int ReferenceNumberSetByUser(String UserReferenceNumber);
        string ConcatenateReferencePart(string firstPart, int secondPart, string thirdPart);
        string PartOfReference(string reference);
    }
}
