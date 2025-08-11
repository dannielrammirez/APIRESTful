using APIRESTful.Application.DTOs.Users;
using APIRESTful.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace APIRESTful.API.Controllers.v1
{
	[ApiController]
	[Route("api/v{version:apiVersion}/[controller]")]
	[ApiVersion("1.0")]
	[Authorize(Roles = "Admin,User")]
	public class UsersController : ControllerBase
	{
		private readonly IUserService _userService;

		public UsersController(IUserService userService)
		{
			_userService = userService;
		}

		[HttpGet]
		[Authorize(Roles = "Admin,User")]
		public async Task<IActionResult> Get([FromQuery] UserQueryParams query)
		{
			var paged = await _userService.GetPagedAsync(query);
			return Ok(paged);
		}

		[HttpGet("{id:guid}")]
		[Authorize]
		public async Task<IActionResult> GetById(Guid id)
		{
			var user = await _userService.GetByIdAsync(id);
			if (user == null) return NotFound();
			return Ok(user);
		}

		[HttpPost]
		[Authorize(Roles = "Admin")]
		public async Task<IActionResult> Create([FromBody] CreateUserDto dto)
		{
			var created = await _userService.CreateAsync(dto);
			return CreatedAtAction(nameof(GetById), new { id = created.Id, version = HttpContext.GetRequestedApiVersion()?.ToString() ?? "1.0" }, created);
		}

		[HttpPut("{id:guid}")]
		[Authorize(Roles = "Admin")]
		public async Task<IActionResult> Update(Guid id, [FromBody] UpdateUserDto dto)
		{
			var updated = await _userService.UpdateAsync(id, dto);
			if (!updated) return NotFound();
			return NoContent();
		}

		[HttpDelete("{id:guid}")]
		[Authorize(Roles = "Admin")]
		public async Task<IActionResult> Delete(Guid id)
		{
			var removed = await _userService.DeleteAsync(id);
			if (!removed) return NotFound();
			return NoContent();
		}
	}
}