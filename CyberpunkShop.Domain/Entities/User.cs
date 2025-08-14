using CyberpunkShop.Domain.Entities.Abstracts;

namespace CyberpunkShop.Domain.Entities;

/// <summary>
/// Пользователь
/// </summary>
public class User : BaseEntity
{
	/// <summary>
	/// Почта
	/// </summary>
	public string Email { get; set; }

	/// <summary>
	/// Хэш пароля
	/// </summary>
	public string PasswordHash { get; set; }

	/// <summary>
	/// Полное имя
	/// </summary>
	public string FullName { get; set; }

	/// <summary>
	/// Адрес
	/// </summary>
	public string Address { get; set; }

	/// <summary>
	/// Корзина
	/// </summary>
	public Cart Cart { get; set; }

	/// <summary>
	/// Избранное
	/// </summary>
	public Favorite Favorite { get; set; }

	/// <summary>
	/// Заказы
	/// </summary>
	public IEnumerable<Order> Orders { get; set; }
}
