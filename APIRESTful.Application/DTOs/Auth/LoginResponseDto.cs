namespace APIRESTful.Application.DTOs.Auth
{
	public class LoginResponseDto
	{
		public string AccessToken { get; set; }
		public string RefreshToken { get; set; }
		public DateTime Expiration { get; set; }
	}
}