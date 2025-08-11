using APIRESTful.Domain.Entities;
using APIRESTful.Domain.Repositories;
using APIRESTful.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace APIRESTful.Infrastructure.Repositories
{
	public class ProductRepository : IProductRepository
	{
		private readonly ApplicationDbContext _context;
		public ProductRepository(ApplicationDbContext context) => _context = context;

		public async Task<Product?> GetByIdAsync(Guid id) =>
			await _context.Products.FindAsync(id);

		public async Task<IEnumerable<Product>> GetAllAsync() =>
			await _context.Products.ToListAsync();

		public async Task<IEnumerable<Product>> GetByNameAsync(string name) =>
			await _context.Products
						 .Where(p => p.Name.Contains(name))
						 .ToListAsync();

		public async Task AddAsync(Product entity) =>
			await _context.Products.AddAsync(entity);

		public void Update(Product entity) =>
			_context.Products.Update(entity);

		public void Remove(Product entity) =>
			_context.Products.Remove(entity);
	}
}