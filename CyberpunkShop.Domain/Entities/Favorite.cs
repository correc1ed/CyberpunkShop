using CyberpunkShop.Domain.Entities.Abstracts;

namespace CyberpunkShop.Domain.Entities;

/// <summary>
/// Избранное
/// </summary>
public class Favorite : BaseEntity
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
	/// Id товаров
	/// </summary>
	public IEnumerable<Guid> ProductIds { get; set; }
}