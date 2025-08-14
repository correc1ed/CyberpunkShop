using CyberpunkShop.Domain.Entities.Abstracts;

namespace CyberpunkShop.Domain.Entities;

/// <summary>
/// Товар
/// </summary>
public class Product : BaseEntity
{
	/// <summary>
	/// Название
	/// </summary>
	public string Name { get; set; }

	/// <summary>
	/// Описание
	/// </summary>
	public string Description { get; set; }

	/// <summary>
	/// Цена
	/// </summary>
	public decimal Price { get; set; }

	/// <summary>
	/// Количество запасов
	/// </summary>
	public int StockQuantity { get; set; }

	/// <summary>
	/// Ссылка на изображение
	/// </summary>
	public string ImageUrl { get; set; }

	/// <summary>
	/// Id категории
	/// </summary>
	public Guid CategoryId { get; set; }

	/// <summary>
	/// Категория
	/// </summary>
	public Category Category { get; set; }

	/// <summary>
	/// Корзины
	/// </summary>
	public IEnumerable<Cart> Carts { get; set; }

	/// <summary>
	/// Заказы
	/// </summary>
	public IEnumerable<Order> Orders { get; set; }

	/// <summary>
	/// Избранные
	/// </summary>
	public IEnumerable<Favorite> Favorites { get; set; }
}
