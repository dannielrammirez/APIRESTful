using APIRESTful.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace APIRESTful.Infrastructure.Configurations
{
	public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
	{
		public void Configure(EntityTypeBuilder<RefreshToken> builder)
		{
			builder.ToTable("RefreshTokens");

			builder.HasKey(rt => rt.Id);

			builder.Property(rt => rt.Token)
				   .IsRequired()
				   .HasMaxLength(200);

			builder.Property(rt => rt.Expires)
				   .IsRequired();

			builder.Property(rt => rt.Created)
				   .IsRequired();

			builder.Property(rt => rt.CreatedByIp)
				   .HasMaxLength(64);

			builder.Property(rt => rt.RevokedByIp)
				   .HasMaxLength(64);

			builder.Property(rt => rt.ReplacedByToken)
				   .HasMaxLength(200);

			builder.Property(rt => rt.ReasonRevoked)
				   .HasMaxLength(250);

			builder.HasIndex(rt => rt.Token)
				   .IsUnique();

			// FK a User (ya definida también desde User)
			builder.HasOne<User>()
				   .WithMany()
				   .HasForeignKey("UserId")
				   .OnDelete(DeleteBehavior.Cascade);
		}
	}
}