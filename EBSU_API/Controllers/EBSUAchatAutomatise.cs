
using EBSU_API.Services;
using EBSUStandardLibrary.AchatAutmatiseDML;
using EBSUStandardLibrary.AchatAutmatiseMDL;
using EBSUStandardLibrary.Utilities;
using Microsoft.AspNetCore.Mvc;
using System;
using EBSU_API.Helpers;
using SAPbobsCOM;
using System.Collections.Generic;
using EBSU_API.Services.Interface;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace EBSU_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EBSUAchatAutomatise : ControllerBase
    {
        private readonly IAchatAutomatiseService _achatAutomatiseService;

        private readonly ISAPAchatAutomatiseSerivce _sapAchatAutomatiseSerivce;
        // GET: api/<EBSUAchatAutomatise>

        // GET api/<ItemController>/5
        public EBSUAchatAutomatise(IAchatAutomatiseService achatAutomatiseService, ISAPAchatAutomatiseSerivce sapAchatAutomatiseSerivce)
        {
            _achatAutomatiseService = achatAutomatiseService;
            _sapAchatAutomatiseSerivce = sapAchatAutomatiseSerivce;
        }

        [HttpGet]
        [Route("GetOnglets")]
        public ActionResult RetournerListeOnglets()
        {
            try
            {
                return Ok(_achatAutomatiseService.RetournerListeOnglets());
            }
            catch (Exception ex)
            {
                Logger.Log(ex.Message);
            }
            return NoContent();
        }

        // GET api/<ItemController>/5
        [HttpGet]
        [Route("GetCategory")]
        public ActionResult GetCategories()
        {
            try
            {
                //return Ok(AchatAutomatiseService.Instance.RetournerListeCategorie().Result);
                using var company = ConnectionFactory.Instance.GetLooseCompany();
                return Ok(_sapAchatAutomatiseSerivce.RetournerListeCategorie(company.company).Result);
                
            }
            catch (Exception ex)
            {
                Logger.Log(ex.Message);
                var s = ex.Message;
            }
            return NoContent();
        }
        // POST api/<ItemController> Not working yet
        [HttpPut]
        [Route("InsertOnglet")]
        public void InsertNewOnglet([FromBody] Onglet value)
        {
            _achatAutomatiseService.InsertNouveauOngletToSQL(value);
        }
        
        [HttpGet]
        [Route("AjouterUnOnglet/OngletName")]
        public ActionResult AjouterUnOnglet(string OngletName)
        {
            _achatAutomatiseService.InsertNouveauOngletToJSON(OngletName);
            return Ok();
        }

        [HttpGet]
        [Route("SaveOnglets")]
        public ActionResult SaveOnglets([FromBody] List<Onglet> onglets)
        {
            _ = _achatAutomatiseService.SaveOngletsListAsync(onglets);
            return Ok();
        }

        //Retourne une liste d'inventaire 
        [HttpGet]
        [Route("GetInventory")]
        public ActionResult RetournerListeInventaire()
        {
            try
            {
                return Ok(_achatAutomatiseService.RetournerListeInventaireAsync().Result);

            //return Ok(AchatAutomatiseService.Instance.RetournerListeInventaire());
            }
            catch (Exception ex)
            {
                Logger.Log(ex.Message);
            //    var s = ex.Message;
            }
            return NoContent();
        }

        //Récemment ajouté pour retourner les BOMS.
        [HttpGet]
        [Route("GetBOM/Document")]
        public ActionResult RetournerListeByDocument(string Document)
        {
            return Ok(_achatAutomatiseService.RetournerListeDocument(Document).Result);
        }
        //Récemment ajouté pour retourner les Wharehouses.
        [HttpGet]
        [Route("GetWhs")]
        public ActionResult RetournerListeOWHS_Wharehouses()
        {
            using CustomCompany connectionCompany = ConnectionFactory.Instance.GetLooseCompany();
            Company EBSU = connectionCompany.company;

            return Ok(_achatAutomatiseService.RetournerListeOWHS_Wharehouses(EBSU));
        }
        //Récemment ajouté pour retourner les  devises.
        [HttpGet]
        [Route("GetCurrency")]
        public ActionResult RetournerListeOCRN_Devises()
        {
            using CustomCompany connectionCompany = ConnectionFactory.Instance.GetLooseCompany();
            Company EBSU = connectionCompany.company;

            return Ok(_achatAutomatiseService.RetournerListeOCRN_Devises(EBSU));
        }
        //Récemment ajouté pour retourner les  langues.
        [HttpGet]
        [Route("GetLanguages")]
        public ActionResult RetournerListeOLNG_Languages()
        {
            using CustomCompany connectionCompany = ConnectionFactory.Instance.GetLooseCompany();
            Company EBSU = connectionCompany.company;

            return Ok(_achatAutomatiseService.RetournerListeOLNG_Languages(EBSU));
        }
        //Récemment ajouté pour retourner les  langues.
        [HttpGet]
        [Route("GetPaymentTerms")]
        public ActionResult RetournerListeOCTG_PaymentTerms()
        {
            using CustomCompany connectionCompany = ConnectionFactory.Instance.GetLooseCompany();
            Company EBSU = connectionCompany.company;

            return Ok(_achatAutomatiseService.RetournerListeOCTG_PaymentTerms(EBSU));
        }
        //Retourner une liste de termes de paiements
        [HttpGet]
        [Route("GetTransportMethod")]
        public ActionResult RetournerListeOSHP_TransportMethod()
        {
            using CustomCompany connectionCompany = ConnectionFactory.Instance.GetLooseCompany();
            Company EBSU = connectionCompany.company;

            return Ok(_achatAutomatiseService.RetournerListeOSHP_TransportMethod(EBSU));
        }
        [HttpGet]
        //This method returns the last price of a bought item depending on the itemcode and the cardcode
        [Route("GetLastPurchasePrice")]
        public ActionResult RetournerDernierPrixAchat(String CardCode, String ItemCode)
        {
            return Ok(_achatAutomatiseService.RetournerDernierPrixAchat(CardCode, ItemCode));
        }
        //this method is used just to create po
        [HttpPut]
        [Route("SavePOInformation")]
        public ActionResult SavePOInformation([FromBody] Transaction_PO_Header tph)
        {
            using CustomCompany connectionCompany = ConnectionFactory.Instance.GetLooseCompany();
            Company EBSU = connectionCompany.company;

            return Ok(_achatAutomatiseService.InsertPO(EBSU, tph));
        }
        [HttpGet]
        [Route("GetLastReferenceNumber")]
        public ActionResult ReturnReferenceNumberIncrementedToUser()
        {
            using CustomCompany connectionCompany = ConnectionFactory.Instance.GetLooseCompany();
            Company EBSU = connectionCompany.company;

            return Ok(_achatAutomatiseService.ReturnReferenceNumberIncrementedToUser(EBSU));
        }

        [HttpGet]
        [Route("ListPurchaseOrder")]
        public ActionResult ListAllPurchaseOrder()
        {
            using CustomCompany connectionCompany = ConnectionFactory.Instance.GetLooseCompany();
            Company EBSU = connectionCompany.company;

            return Ok(SAPHelper.SapApiDAO.Instance.ListAllPurchaseOrder(EBSU));
        }
        [HttpGet]
        [Route("PurchaseOrderLinesById")]
        public ActionResult PurchaseOrderLinesById(string purchaseOrderId)
        {
            using CustomCompany connectionCompany = ConnectionFactory.Instance.GetLooseCompany();
            Company EBSU = connectionCompany.company;

            return Ok(SAPHelper.SapApiDAO.Instance.PurchaseOrderLinesById(EBSU, purchaseOrderId));
        }



    }
}
