using CyberpunkShop.Domain.Entities.Abstracts;

namespace CyberpunkShop.Domain.Entities.SecondaryEntities;

/// <summary>
/// Товар в корзине
/// </summary>
public class CartProduct : BaseEntity
{
	/// <summary>
	/// Id продукта
	/// </summary>
	public Guid ProductId { get; set; }

	/// <summary>
	/// Количество
	/// </summary>
	public int Quantity { get; set; }
}