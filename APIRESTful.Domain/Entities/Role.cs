using APIRESTful.Domain.Common;

namespace APIRESTful.Domain.Entities
{
	public class Role : BaseEntity
	{
		public string Name { get; private set; } = string.Empty;

		// Backing field para relación muchos-a-muchos
		private readonly List<UserRole> _users = new();
		public IReadOnlyCollection<UserRole> Users => _users.AsReadOnly();

		protected Role() { }

		public Role(string name)
		{
			if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Role name required");
			Name = name.Trim();
		}
	}
}