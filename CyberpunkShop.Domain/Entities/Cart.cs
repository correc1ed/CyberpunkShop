using CyberpunkShop.Domain.Entities.Abstracts;
using CyberpunkShop.Domain.Entities.SecondaryEntities;

namespace CyberpunkShop.Domain.Entities;

/// <summary>
/// Корзина
/// </summary>
public class Cart : BaseEntity
{
	/// <summary>
	/// Id пользователя
	/// </summary>
	public Guid UserId { get; set; }

	/// <summary>
	/// Пользователь
	/// </summary>
	public User User { get; set; }

	/// <summary>
	/// Список продуктов
	/// </summary>
	public IEnumerable<CartProduct> Products { get; set; }
}