using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EBSU_PRINT_API.Models.Dto
{
    public class ItemBackerDTO
    {
        public string ItemCode { get; set; }
        public double TotalQuantity { get; set; }
        public int BackerQty { get; set; }
        public double QtyByBacker { get; set; }
        public double QtyByPallet { get; set; }
        public double LastBackerQty { get; set; }
        public string BuildType { get; set; }
    }
}
