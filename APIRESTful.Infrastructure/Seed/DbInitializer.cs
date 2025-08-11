using APIRESTful.Domain.Entities;
using APIRESTful.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace APIRESTful.Infrastructure.Seed
{
	public static class DbInitializer
	{
		private static readonly Guid AdminRoleId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
		private static readonly Guid UserRoleId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");

		private const string AdminRoleName = "Admin";
		private const string UserRoleName = "User";

		// Usuarios demo (cámbialos en prod)
		private const string AdminEmail = "admin@api.local";
		private const string AdminUser = "admin";
		private const string AdminPass = "Admin123!";

		private const string GuestEmail = "invitado@api.local";
		private const string GuestUser = "invitado";
		private const string GuestPass = "Invitado123!";

		public static async Task SeedAsync(IServiceProvider services)
		{
			using var scope = services.CreateScope();
			var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

			// 1) Aplica migraciones pendientes
			await db.Database.MigrateAsync();

			// 2) Roles
			var adminRole = await db.Roles.FirstOrDefaultAsync(r => r.Name == AdminRoleName);
			if (adminRole is null)
			{
				adminRole = new Role(AdminRoleName);
				typeof(Role).GetProperty("Id")!.SetValue(adminRole, AdminRoleId);
				db.Roles.Add(adminRole);
			}

			var userRole = await db.Roles.FirstOrDefaultAsync(r => r.Name == UserRoleName);
			if (userRole is null)
			{
				userRole = new Role(UserRoleName);
				typeof(Role).GetProperty("Id")!.SetValue(userRole, UserRoleId);
				db.Roles.Add(userRole);
			}

			await db.SaveChangesAsync();

			// 3) Usuario Admin
			var admin = await db.Users.FirstOrDefaultAsync(u => u.Email == AdminEmail);
			if (admin is null)
			{
				var hash = BCrypt.Net.BCrypt.HashPassword(AdminPass);
				admin = new User(email: AdminEmail, passwordHash: hash, fullName: "Administrador", username: AdminUser);
				admin.AddRole(adminRole);   // Admin
				admin.AddRole(userRole);    // También User si quieres
				db.Users.Add(admin);
			}

			// 4) Usuario Invitado
			var guest = await db.Users.FirstOrDefaultAsync(u => u.Email == GuestEmail);
			if (guest is null)
			{
				var hash = BCrypt.Net.BCrypt.HashPassword(GuestPass);
				guest = new User(email: GuestEmail, passwordHash: hash, fullName: "Invitado", username: GuestUser);
				guest.AddRole(userRole); // Solo rol User
				db.Users.Add(guest);
			}

			await db.SaveChangesAsync();

			// 5) Reasegurar asignaciones (por si los usuarios ya existían)
			if (!await db.UserRoles.AnyAsync(ur => ur.UserId == admin.Id && ur.RoleId == adminRole.Id))
			{
				admin.AddRole(adminRole);
			}
			if (!await db.UserRoles.AnyAsync(ur => ur.UserId == admin.Id && ur.RoleId == userRole.Id))
			{
				admin.AddRole(userRole);
			}
			if (!await db.UserRoles.AnyAsync(ur => ur.UserId == guest.Id && ur.RoleId == userRole.Id))
			{
				guest.AddRole(userRole);
			}

			await db.SaveChangesAsync();
		}
	}
}