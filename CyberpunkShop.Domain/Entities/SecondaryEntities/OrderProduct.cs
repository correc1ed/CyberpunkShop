using CyberpunkShop.Domain.Entities.Abstracts;

namespace CyberpunkShop.Domain.Entities.SecondaryEntities;

/// <summary>
/// Товар в заказе
/// </summary>
public class OrderProduct : BaseEntity
{
	/// <summary>
	/// Id продукта
	/// </summary>
	public Guid ProductId { get; set; }

	/// <summary>
	/// Количество
	/// </summary>
	public int Quantity { get; set; }

	/// <summary>
	/// Фиксированная цена
	/// </summary>
	public decimal UnitPrice { get; set; }
}
