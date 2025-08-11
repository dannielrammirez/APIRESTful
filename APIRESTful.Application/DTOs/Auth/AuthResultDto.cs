namespace APIRESTful.Application.DTOs.Auth
{
	public record LoginRequestDto(string Email, string Password);
	public record RefreshRequestDto(string RefreshToken);
	public record RevokeTokenRequestDto(string RefreshToken);

	public class AuthResultDto
	{
		public bool Succeeded { get; set; }
		public string? AccessToken { get; set; }
		public string? RefreshToken { get; set; }
		public DateTime ExpiresAt { get; set; }
		public string? ErrorMessage { get; set; }
	}
}