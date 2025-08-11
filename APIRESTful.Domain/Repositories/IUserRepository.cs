using APIRESTful.Domain.Entities;

namespace APIRESTful.Domain.Repositories
{
	public interface IUserRepository : IRepository<User>
	{
		Task<User?> GetByUsernameAsync(string username);
		Task<User?> GetByEmailAsync(string email);
	}
}