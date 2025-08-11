using APIRESTful.Domain.Common;
using APIRESTful.Domain.Enums;
using APIRESTful.Domain.Exceptions;

namespace APIRESTful.Domain.Entities
{
	public class User : AuditableEntity
	{
		public string Username { get; private set; } = string.Empty;
		public string Email { get; private set; } = string.Empty;
		public string PasswordHash { get; private set; } = string.Empty;
		public string? FullName { get; private set; }
		public EnumUserState Estado { get; private set; } = EnumUserState.Active;

		private readonly List<UserRole> _roles = new();
		public IReadOnlyCollection<UserRole> Roles => _roles.AsReadOnly();

		private readonly List<RefreshToken> _refreshTokens = new();
		public IReadOnlyCollection<RefreshToken> RefreshTokens => _refreshTokens.AsReadOnly();

		protected User() { }

		public User(string email, string passwordHash, string? fullName = null, string? username = null)
		{
			SetEmail(email);
			SetPasswordHash(passwordHash);
			if (!string.IsNullOrWhiteSpace(username)) Username = username.Trim();
			FullName = fullName;
			SetCreated();
		}

		public void SetEmail(string email)
		{
			if (string.IsNullOrWhiteSpace(email)) throw new DomainException("Email es requerido");
			// Aquí podrías añadir validador de formato
			Email = email.Trim().ToLowerInvariant();
			SetUpdated();
		}

		public void SetPasswordHash(string newHash)
		{
			if (string.IsNullOrWhiteSpace(newHash)) throw new DomainException("PasswordHash inválido");
			PasswordHash = newHash;
			SetUpdated();
		}

		public void SetFullName(string? fullName)
		{
			FullName = string.IsNullOrWhiteSpace(fullName) ? null : fullName.Trim();
			SetUpdated();
		}

		public void AddRole(Role role)
		{
			if (role == null) throw new DomainException("Role inválido");
			if (_roles.Any(r => r.RoleId == role.Id)) return; // evitar duplicados
			_roles.Add(new UserRole(this, role));
			SetUpdated();
		}

		public void RemoveRole(Guid roleId)
		{
			var existing = _roles.FirstOrDefault(r => r.RoleId == roleId);
			if (existing != null)
			{
				_roles.Remove(existing);
				SetUpdated();
			}
		}

		public void AddRefreshToken(RefreshToken token)
		{
			if (token == null) throw new DomainException("RefreshToken inválido");
			_refreshTokens.Add(token);
			SetUpdated();
		}

		public void RevokeRefreshToken(string token, string? reason = null, string? replacedByToken = null, string? revokedByIp = null)
		{
			var t = _refreshTokens.FirstOrDefault(r => r.Token == token);
			if (t == null) throw new DomainException("Refresh token no encontrado");
			t.Revoke(reason, replacedByToken, revokedByIp);
			SetUpdated();
		}

		public void Deactivate()
		{
			Estado = EnumUserState.Inactive;
			SetUpdated();
		}
	}
}