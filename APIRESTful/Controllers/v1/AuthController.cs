using APIRESTful.Application.DTOs.Auth;
using APIRESTful.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace APIRESTful.API.Controllers.v1
{
	[ApiController]
	[Route("api/v{version:apiVersion}/[controller]")]
	[ApiVersion("1.0")]
	public class AuthController : ControllerBase
	{
		private readonly IAuthService _authService;

		public AuthController(IAuthService authService)
		{
			_authService = authService;
		}

		[HttpPost("login")]
		public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
		{
			var result = await _authService.LoginAsync(request.Email, request.Password, HttpContext.Connection.RemoteIpAddress?.ToString());
			if (!result.Succeeded) return Unauthorized(new { message = result.ErrorMessage });

			return Ok(result);
		}

		[HttpPost("refresh")]
		public async Task<IActionResult> Refresh([FromBody] RefreshRequestDto request)
		{
			var result = await _authService.RefreshTokenAsync(request.RefreshToken, HttpContext.Connection.RemoteIpAddress?.ToString());
			if (!result.Succeeded) return Unauthorized(new { message = result.ErrorMessage });

			return Ok(result);
		}

		[HttpPost("revoke")]
		public async Task<IActionResult> Revoke([FromBody] RevokeTokenRequestDto request)
		{
			await _authService.RevokeRefreshTokenAsync(request.RefreshToken);
			return NoContent();
		}
	}
}