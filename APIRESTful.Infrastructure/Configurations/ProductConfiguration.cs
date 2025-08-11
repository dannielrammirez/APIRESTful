using APIRESTful.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace APIRESTful.Infrastructure.Configurations
{
	public class ProductConfiguration : IEntityTypeConfiguration<Product>
	{
		public void Configure(EntityTypeBuilder<Product> builder)
		{
			builder.ToTable("Products");

			builder.HasKey(p => p.Id);

			builder.Property(p => p.Name)
				   .IsRequired()
				   .HasMaxLength(120);

			builder.Property(p => p.Description)
				   .HasMaxLength(500);

			builder.Property(p => p.Price)
				   .HasPrecision(18, 2) // o HasColumnType("decimal(18,2)")
				   .IsRequired();

			builder.Property(p => p.Stock)
				   .IsRequired();

			builder.Property(p => p.CreatedAt).IsRequired();
			builder.Property(p => p.UpdatedAt);
			builder.Property(p => p.IsDeleted).HasDefaultValue(false);

			// Token de concurrencia
			builder.Property(p => p.RowVersion)
				   .IsRowVersion(); // byte[] RowVersion en entidad

			builder.HasIndex(p => p.Name);
		}
	}
}