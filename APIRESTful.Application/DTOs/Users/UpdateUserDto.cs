namespace APIRESTful.Application.DTOs.Users
{
	public class UpdateUserDto
	{
		public string? FullName { get; set; }
		public string[]? Roles { get; set; }
	}
}