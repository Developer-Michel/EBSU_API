using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EBSU_PRINT_API.Models.Dto
{
  public class ShipToDTO
  {

    public string CardName { get; set; }
    public string Phone1 { get; set; }
    public string Street { get; set; }
    public string City { get; set; }
    public string ZipCode { get; set; }
    public string State { get; set; }
    public string Address2 { get; set; }
    public bool PrivateHouse { get; set; }

  }
}