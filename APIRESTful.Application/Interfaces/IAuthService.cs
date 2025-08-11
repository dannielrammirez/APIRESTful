using APIRESTful.Application.DTOs.Auth;

namespace APIRESTful.Application.Interfaces
{
	public interface IAuthService
	{
		Task<AuthResultDto> LoginAsync(string email, string password, string? ipAddress = null);
		Task<AuthResultDto> RefreshTokenAsync(string refreshToken, string? ipAddress = null);
		Task RevokeRefreshTokenAsync(string refreshToken);
	}
}