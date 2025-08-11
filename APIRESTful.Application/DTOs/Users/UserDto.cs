namespace APIRESTful.Application.DTOs.Users
{
	public class UserDto
	{
		public Guid Id { get; set; }
		public string Email { get; set; } = string.Empty;
		public string? FullName { get; set; }
		public string[] Roles { get; set; } = Array.Empty<string>();
	}
}