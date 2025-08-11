namespace APIRESTful.Application.DTOs.Users
{
	public class CreateUserDto
	{
		public string Email { get; set; } = string.Empty;
		public string Password { get; set; } = string.Empty;
		public string? FullName { get; set; }
		public string[] Roles { get; set; } = Array.Empty<string>();
	}
}