using APIRESTful.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace APIRESTful.Infrastructure.Data
{
	public class ApplicationDbContext : DbContext
	{
		// Recomendado: dejar el comportamiento por defecto (Tracking) y usar AsNoTracking en queries de lectura
		public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
			: base(options) { }

		public DbSet<User> Users => Set<User>();
		public DbSet<Role> Roles => Set<Role>();
		public DbSet<UserRole> UserRoles => Set<UserRole>();
		public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

		public DbSet<Product> Products => Set<Product>();

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			// Aplica todas las configuraciones de IEntityTypeConfiguration<> en este assembly
			modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

			base.OnModelCreating(modelBuilder);
		}
	}
}