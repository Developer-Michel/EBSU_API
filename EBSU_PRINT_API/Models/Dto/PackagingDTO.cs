using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EBSU_PRINT_API.Models.Dto
{
    public class PackagingDTO
  {
    public string linkID { get; set; }
        public int pCount { get; set; }
        public OrderDTO order { get; set; }
        public ParcelDTO[] parcels { get; set; }
        public string address { get; set; }
        public string transporter { get; set; }

        public PackagingDTO()
    {

    }

    public PackagingDTO(string linkID, int pCount, OrderDTO order, ParcelDTO[] parcels, string address = "", string transporter = "")
    {
      this.linkID = linkID;
      this.pCount = pCount;
      this.order = order;
      this.parcels = parcels;
      this.address = address;
      this.transporter = transporter;
    }

    public int GetParcelNumber(ParcelDTO parcel)
    {
      return parcels.Where(x => x.type.ToLower() != "paquet")
        .ToList().FindIndex(x => x == parcel) + 1;
    }

    public int GetParcelCount()
    {
      int count = 0;

      foreach (var parcel in parcels)
      {
        if (!parcel.type.Equals("paquet", StringComparison.OrdinalIgnoreCase))
        {
          count++;
        }
      }

      return count > pCount? count : pCount;
    }

    public int GetPackageCount() {

      int count = 0;

      foreach (var parcel in parcels) {
        if (parcel.type.Equals("paquet", StringComparison.OrdinalIgnoreCase)) {
          count++;
        }
      }

      return count;
    }


    public int GetPackageNumber(ParcelDTO packet)
    {
      return parcels.Where(x => x.type.ToLower() == "paquet")
        .ToList().FindIndex(x => x == packet) + 1;
    }

    public int ParcelCount
    {
      get
      {
        if (pCount >= parcels.Length)
          return pCount;
        else
          return parcels.Length;
      }
      set
      {
        pCount = value;
      }
    }

    
  }
}