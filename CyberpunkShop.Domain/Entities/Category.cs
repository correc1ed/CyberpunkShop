using CyberpunkShop.Domain.Entities.Abstracts;

namespace CyberpunkShop.Domain.Entities;

/// <summary>
/// Категория товаров
/// </summary>
public class Category : BaseEntity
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
	/// Список продуктов, относящихся к этой категории
	/// </summary>
	public IEnumerable<Product> Products { get; set; }
}
