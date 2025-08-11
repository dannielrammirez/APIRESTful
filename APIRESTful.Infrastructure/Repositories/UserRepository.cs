using APIRESTful.Domain.Entities;
using APIRESTful.Domain.Repositories;
using APIRESTful.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace APIRESTful.Infrastructure.Repositories
{
	public class UserRepository : IUserRepository
	{
		private readonly ApplicationDbContext _context;
		public UserRepository(ApplicationDbContext context) => _context = context;

		public async Task<User?> GetByIdAsync(Guid id) =>
			await _context.Users.FindAsync(id);

		public async Task<IEnumerable<User>> GetAllAsync() =>
			await _context.Users.ToListAsync();

		public async Task<User?> GetByUsernameAsync(string username) =>
			await _context.Users.FirstOrDefaultAsync(u => u.Username == username);

		public async Task<User?> GetByEmailAsync(string email) =>
			await _context.Users.FirstOrDefaultAsync(u => u.Email == email);

		public async Task AddAsync(User entity) =>
			await _context.Users.AddAsync(entity);

		public void Update(User entity) =>
			_context.Users.Update(entity);

		public void Remove(User entity) =>
			_context.Users.Remove(entity);
	}
}