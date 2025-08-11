namespace APIRESTful.Application.DTOs.Common
{
	public class PagedResult<T>
	{
		public long Total { get; set; }
		public int Page { get; set; }
		public int PageSize { get; set; }
		public IEnumerable<T> Items { get; set; } = Enumerable.Empty<T>();
	}
}