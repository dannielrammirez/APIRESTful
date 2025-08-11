using APIRESTful.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace APIRESTful.Infrastructure.Configurations
{
	public class RoleConfiguration : IEntityTypeConfiguration<Role>
	{
		public void Configure(EntityTypeBuilder<Role> builder)
		{
			builder.ToTable("Roles");

			builder.HasKey(r => r.Id);

			builder.Property(r => r.Name)
				   .IsRequired()
				   .HasMaxLength(50);

			builder.HasIndex(r => r.Name)
				   .IsUnique();

			// Relación Role -> UserRole (backing field interno en Role si lo usas)
			builder.HasMany(typeof(UserRole), "_users")
				   .WithOne(nameof(UserRole.Role))
				   .HasForeignKey(nameof(UserRole.RoleId))
				   .OnDelete(DeleteBehavior.Cascade);
		}
	}
}