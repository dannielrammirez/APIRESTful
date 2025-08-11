using APIRESTful.Domain.Common;
using APIRESTful.Domain.Exceptions;

namespace APIRESTful.Domain.Entities
{
	public class RefreshToken : BaseEntity
	{
		public string Token { get; private set; } = string.Empty;
		public DateTime Expires { get; private set; }
		public DateTime Created { get; private set; }
		public string CreatedByIp { get; private set; } = string.Empty;
		public DateTime? Revoked { get; private set; }
		public string? RevokedByIp { get; private set; }
		public string? ReplacedByToken { get; private set; }
		public string? ReasonRevoked { get; private set; }
		public Guid UserId { get; private set; }

		protected RefreshToken() { } // EF

		public RefreshToken(string token, DateTime expires, string createdByIp, Guid userId)
		{
			if (string.IsNullOrWhiteSpace(token))
				throw new DomainException("El token no puede estar vacío");

			Token = token;
			Expires = expires;
			Created = DateTime.UtcNow;
			CreatedByIp = createdByIp;
			UserId = userId;
		}

		public bool IsExpired => DateTime.UtcNow >= Expires;
		public bool IsActive => Revoked == null && !IsExpired;

		public void Revoke(string reason, string revokedByIp, string? replacedByToken = null)
		{
			if (IsActive == false)
				throw new DomainException("No se puede revocar un token inactivo");

			Revoked = DateTime.UtcNow;
			RevokedByIp = revokedByIp;
			ReasonRevoked = reason;
			ReplacedByToken = replacedByToken;
		}
	}
}