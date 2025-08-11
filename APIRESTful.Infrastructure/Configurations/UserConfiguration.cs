using APIRESTful.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace APIRESTful.Infrastructure.Configurations
{
	public class UserConfiguration : IEntityTypeConfiguration<User>
	{
		public void Configure(EntityTypeBuilder<User> builder)
		{
			builder.ToTable("Users");

			builder.HasKey(u => u.Id);

			builder.Property(u => u.Username).HasMaxLength(50);

			builder.Property(u => u.Email)
				   .IsRequired()
				   .HasMaxLength(120);

			builder.HasIndex(u => u.Email).IsUnique();

			builder.Property(u => u.PasswordHash)
				   .IsRequired()
				   .HasMaxLength(200);

			builder.Property(u => u.FullName).HasMaxLength(120);

			builder.Property(u => u.Estado).IsRequired();

			builder.Property(u => u.CreatedAt).IsRequired();
			builder.Property(u => u.UpdatedAt);
			builder.Property(u => u.IsDeleted).HasDefaultValue(false);

			// ---------- Roles (usa navegación pública y backing field) ----------
			builder.HasMany(u => u.Roles)
				   .WithOne(ur => ur.User)
				   .HasForeignKey(ur => ur.UserId)
				   .OnDelete(DeleteBehavior.Cascade);

			builder.Navigation(u => u.Roles)
				   .UsePropertyAccessMode(PropertyAccessMode.Field);

			// Vincular explícitamente el backing field "_roles"
			builder.Metadata.FindNavigation(nameof(User.Roles))?
				   .SetField("_roles");

			// ---------- RefreshTokens (usa navegación pública y backing field) ----------
			builder.HasMany(u => u.RefreshTokens)
				   .WithOne() // si no expones navegación a User desde RefreshToken
				   .HasForeignKey(rt => rt.UserId)
				   .OnDelete(DeleteBehavior.Cascade);

			builder.Navigation(u => u.RefreshTokens)
				   .UsePropertyAccessMode(PropertyAccessMode.Field);

			builder.Metadata.FindNavigation(nameof(User.RefreshTokens))?
				   .SetField("_refreshTokens");
		}
	}
}