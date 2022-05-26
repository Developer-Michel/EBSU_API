
using System.Collections.Generic;

namespace EBSU_PRINT_API.Models.Dto
{
	public class ParcelDTO
	{
		public int number { get; set; }
		public string linkID { get; set; }
		public string type { get; set; }
		public float weight { get; set; }
		public byte width { get; set; }
		public byte length { get; set; }
		public byte height { get; set; }
		public ProductDTO[] products { get; set; }
		private string[] distinctProducts { get; set; }
		public short morceauxNumber { get; set; }

		public ParcelDTO()
		{

		}

		public ParcelDTO(int number, string linkID, string type, float weight, byte width, byte length, byte height, ProductDTO[] products)
		{
			this.number = number;
			this.linkID = linkID;
			this.type = type;
			this.weight = weight;
			this.width = width;
			this.length = length;
			this.height = height;
			this.products = products;
		}

		//public short Morceaux
		//{
		//	get
		//	{
		//		return (short)products.Length;
		//	}
		//}

		public string GetProductsIDString()
		{
			string str = "";
			for (int i = 0; i < products.Length; i++)
			{
				str += products[i].linkID;
				if (i < products.Length - 1)
					str += ",";
			}
			return str;
		}

		public string Product(int i)
		{
			return DistinctProducts[i];
		}

		public int ProductCount(string itemCode)
		{
			int i = 0;
			foreach(ProductDTO product in products)
			{
				if (product.itemCode == itemCode)
					i++;
			}
			return i;
		}

		public string[] DistinctProducts
		{
			get
			{
				if (distinctProducts == null)
				{
					List<string> itemcodes = new List<string>();
					foreach(ProductDTO product in products)
					{
						if (!itemcodes.Contains(product.itemCode)){
							itemcodes.Add(product.itemCode);
						}
					}
					distinctProducts = itemcodes.ToArray();
				}
				return distinctProducts;
			}
			set
			{
				distinctProducts = value;
			}
		}
	}
}