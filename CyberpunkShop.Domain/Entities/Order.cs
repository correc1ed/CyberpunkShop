using CyberpunkShop.Domain.Entities.Abstracts;
using CyberpunkShop.Domain.Entities.SecondaryEntities;

namespace CyberpunkShop.Domain.Entities;

/// <summary>
/// Заказ
/// </summary>
public class Order : BaseEntity
{
	/// <summary>
	/// Суммарная цена
	/// </summary>
	public decimal TotalAmount { get; set; }

	/// <summary>
	/// Статус
	/// </summary>
	public string Status { get; set; }

	/// <summary>
	/// Адрес отправки
	/// </summary>
	public string ShippingAddress { get; set; }

	/// <summary>
	/// Id пользователя
	/// </summary>
	public Guid UserId { get; set; }

	/// <summary>
	/// Пользователь
	/// </summary>
	public User User { get; set; }

	/// <summary>
	/// Товары в заказе с деталями
	/// </summary>
	public IEnumerable<OrderProduct> Products { get; set; }
}