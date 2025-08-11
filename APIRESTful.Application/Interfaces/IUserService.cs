using APIRESTful.Application.DTOs.Common;
using APIRESTful.Application.DTOs.Users;

namespace APIRESTful.Application.Interfaces
{
	public interface IUserService
	{
		Task<PagedResult<UserDto>> GetPagedAsync(UserQueryParams query);
		Task<UserDto?> GetByIdAsync(Guid id);
		Task<UserDto> CreateAsync(CreateUserDto dto);
		Task<bool> UpdateAsync(Guid id, UpdateUserDto dto);
		Task<bool> DeleteAsync(Guid id);
	}
}