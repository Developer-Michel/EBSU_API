using EBSU_API.Helpers;
using EBSUStandardLibrary.AchatAutmatiseDML;
using EBSUStandardLibrary.AchatAutmatiseMDL;
using EBSUStandardLibrary.Utilities;
using Microsoft.Extensions.Configuration;
using SAPbobsCOM;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using EBSU_API.Services.Interface;

namespace EBSU_API.Services
{
    public class SAPAchatAutomatiseService:ISAPAchatAutomatiseSerivce
    {
        private readonly IAchatAutomatiseService _achatAutomatiseService;
        public SAPAchatAutomatiseService(IAchatAutomatiseService achatAutomatiseService)
        {
            _achatAutomatiseService = achatAutomatiseService;
        }





        public bool InsertPoInfo(Company EBSU, Transaction_PO_Header tph)
        {
            if (EBSU.Connected)
            {
                Console.WriteLine("Connection Succeed !");
            }
            SAPbobsCOM.Documents PuchaseOrder = (Documents)EBSU.GetBusinessObject(BoObjectTypes.oPurchaseOrders);

            //command.Parameters.Add("TrxNum",SqlDbType.Int).Value= tph.TrxNum;
            PuchaseOrder.CardName = _achatAutomatiseService.GetCardCodeByCardName(EBSU, tph.Details.FirstOrDefault().CardName);
            PuchaseOrder.DocDate = tph.DocDate;
            PuchaseOrder.DocDueDate = tph.DocDueDate;
            PuchaseOrder.NumAtCard = _achatAutomatiseService.SetPoReferenceNumberToSendToDatabase(EBSU, tph.Reference);//Besoin d'une méthode pour aller récupérer le numéro de référence
            PuchaseOrder.DocCurrency = tph.Currency.CurrencyCode;

            PuchaseOrder.TransportationCode = tph.transportMethod.TransportCode;

            if (tph.Series != 0)
            {

                PuchaseOrder.Series = tph.Series;
            }
            else PuchaseOrder.Series = 0;
            // Pour l'instant le numéro de série restera null
            if (tph.address == null)
            {
                PuchaseOrder.Address = null;
            }
            else PuchaseOrder.Address = tph.address.StreetNo + ", " + tph.address.Street + " " + tph.address.City + " " + tph.address.ZipCode + " " + tph.address.Country;


            //  PuchaseOrder.GroupNumber = tph.GroupNum;

            int res = PuchaseOrder.Add();
            //Add the PO Detail

            foreach (Transaction_PO_Detail d in tph.Details)
            {
                if (d != null)
                {
                    InsertPoDetail(EBSU, d);
                }

            }


            if (res != 0)
            {
                //ConnectionFactory.Instance.GetSapCompany().Disconnect();
                return false;

            }

            return true;


        }
        //Add detail straight to SAP Business One
        public void InsertPoDetail(Company EBSU, Transaction_PO_Detail tpd)
        {

            SAPbobsCOM.Document_Lines PODetail = (Document_Lines)EBSU.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oPurchaseOrders);

            PODetail.ItemCode = tpd.ItemCode;
            PODetail.Price = tpd.PurchasePrice;
            PODetail.WarehouseCode = tpd.WhsCode;
            PODetail.Quantity = tpd.QtyAchat;
            PODetail.ShipDate = tpd.ShipDate;
            // PODetail.UnitsOfMeasurment= tpd.UomEntry;
            PODetail.LineTotal = tpd.LineTotal;

            PODetail.Add();

        }

        public async Task<IList<Categorie>> RetournerListeCategorie(Company EBSU)
        {
            List<Categorie> list = new List<Categorie>();
            int id = 0;
            try
            {
                SAPbobsCOM.Recordset Rset = (Recordset)EBSU.GetBusinessObject(BoObjectTypes.BoRecordset);

                Rset.DoQuery("select ItmsGrpCod, ItmsGrpNam from OITB");
                Rset.MoveFirst();
                for (int i = 0; i < Rset.RecordCount; i++)
                {
                    list.Add(
                        new Categorie
                        {
                            Id = id++,
                            GroupeCode = Convert.ToInt16(Rset.Fields.Item("ItmsGrpCod").Value),
                            GroupeName = Rset.Fields.Item("ItmsGrpNam").Value.ToString(),
                            OngletId = -1
                        });
                    Rset.MoveNext();
                }
            }
            catch (Exception ex)
            {
                Logger.Log(ex.Message);
            }

            return list;
        }

    }
}
