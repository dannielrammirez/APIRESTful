using APIRESTful.Domain.Common;
using APIRESTful.Domain.Exceptions;

namespace APIRESTful.Domain.Entities
{
	public class Product : AuditableEntity
	{
		public string Name { get; private set; } = string.Empty;
		public string? Description { get; private set; }
		public decimal Price { get; private set; }
		public int Stock { get; private set; }

		// Concurrency token (configurar en EF Fluent API)
		public byte[]? RowVersion { get; private set; }

		protected Product() { }

		public Product(string name, decimal price, int stock = 0, string? description = null)
		{
			if (string.IsNullOrWhiteSpace(name)) throw new DomainException("Name requerido");
			if (price < 0) throw new DomainException("Price inválido");
			if (stock < 0) throw new DomainException("Stock inválido");

			Name = name.Trim();
			Price = price;
			Stock = stock;
			Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
			SetCreated();
		}

		public void Update(string? name, decimal? price, int? stock, string? description)
		{
			if (name != null)
			{
				if (string.IsNullOrWhiteSpace(name)) throw new DomainException("Name inválido");
				Name = name.Trim();
			}
			if (price.HasValue)
			{
				if (price.Value < 0) throw new DomainException("Price inválido");
				Price = price.Value;
			}
			if (stock.HasValue)
			{
				if (stock.Value < 0) throw new DomainException("Stock inválido");
				Stock = stock.Value;
			}
			if (description != null)
			{
				Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
			}
			SetUpdated();
		}

		public void DecreaseStock(int qty)
		{
			if (qty <= 0) throw new DomainException("Cantidad inválida");
			if (qty > Stock) throw new DomainException("Stock insuficiente");
			Stock -= qty;
			SetUpdated();
		}

		public void IncreaseStock(int qty)
		{
			if (qty <= 0) throw new DomainException("Cantidad inválida");
			Stock += qty;
			SetUpdated();
		}
	}
}