namespace APIRESTful.Domain.Repositories
{
	public interface IUnitOfWork
	{
		IUserRepository Users { get; }
		IProductRepository Products { get; }
		Task<int> SaveChangesAsync();
	}
}