namespace EBSU_PRINT_API.Models.Dto
{
	public class ProductDTO
	{
		public string itemCode { get; set; }
		public float weight { get; set; }
		public int purPackUn { get; set; }
		public string linkID { get; set; }
		public bool onParcel { get; set; }
		public string barcode { get; set; }

		public ProductDTO()
		{

		}

		public ProductDTO(string itemCode, float weight, int purPackUn, string linkID, bool onParcel, string barcode)
		{
			this.itemCode = itemCode;
			this.weight = weight;
			this.purPackUn = purPackUn;
			this.linkID = linkID;
			this.onParcel = onParcel;
			this.barcode = barcode;
		}

	}
}