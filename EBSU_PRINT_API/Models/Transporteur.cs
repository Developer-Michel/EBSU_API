using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EBSU_PRINT_API.Models
{
  public class Transporteur
  {
    public string code;
    public string name;
    public string info1;
    public string info2;
    public string website;
    public string NIR;
    public string contactAdress;
  
    public enum Freight_charges
    {
      COLLECT,
      PREPAID
    }

    public Freight_charges charge;


    public Transporteur(short? trnspCode, string trnspName, string trnspName2, string u_extra_info_1, string u_extra_info_2, string u_website_link, string u_NIR)
    {
      this.code = trnspCode.ToString();
      this.name = trnspName;
      this.info1 = u_extra_info_1;
      this.info2 = u_extra_info_2;
      this.website = u_website_link;
      this.NIR = u_NIR;
      this.contactAdress = "";
    }

  }
}