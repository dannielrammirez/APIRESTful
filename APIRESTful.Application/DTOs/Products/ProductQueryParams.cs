namespace APIRESTful.Application.DTOs.Products
{
	public class ProductQueryParams
	{
		public int Page { get; set; } = 1;
		public int PageSize { get; set; } = 20;
		public string? Search { get; set; }
		public string? Sort { get; set; }
		public string? Order { get; set; }
	}
}