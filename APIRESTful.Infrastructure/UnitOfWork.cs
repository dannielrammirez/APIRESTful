using APIRESTful.Domain.Repositories;
using APIRESTful.Infrastructure.Data;
using APIRESTful.Infrastructure.Repositories;

namespace APIRESTful.Infrastructure
{
	public class UnitOfWork : IUnitOfWork
	{
		private readonly ApplicationDbContext _context;

		public IUserRepository Users { get; }
		public IProductRepository Products { get; }

		public UnitOfWork(ApplicationDbContext context)
		{
			_context = context;
			Users = new UserRepository(_context);
			Products = new ProductRepository(_context);
		}

		public async Task<int> SaveChangesAsync() =>
			await _context.SaveChangesAsync();
	}
}