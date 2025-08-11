using APIRESTful.Domain.Entities;

namespace APIRESTful.Domain.Repositories
{
	public interface IProductRepository : IRepository<Product>
	{
		Task<IEnumerable<Product>> GetByNameAsync(string name);
	}
}