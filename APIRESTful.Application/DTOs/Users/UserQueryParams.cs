namespace APIRESTful.Application.DTOs.Users
{
	public class UserQueryParams
	{
		public int Page { get; set; } = 1;
		public int PageSize { get; set; } = 20;
		public string? Search { get; set; }
		public string? Sort { get; set; }
		public string? Order { get; set; }
	}
}