using System.Collections.Generic;

namespace EBSU_PRINT_API.Models.Dto
{
	public class OrderDTO
	{
		public int docEntry { get; set; }
		public string numAtCard { get; set; }
		public string cardName { get; set; }
		public ProductDTO[] products { get; set; }
		public string type { get; set; }

		public OrderDTO()
		{

		}

		public OrderDTO(int docEntry,string type, string numAtCard, string cardName, ProductDTO[] products)
		{
			this.docEntry = docEntry;
			this.numAtCard = numAtCard;
			this.cardName = cardName;
			this.products = products;
      this.type = type;
		}
	}
}