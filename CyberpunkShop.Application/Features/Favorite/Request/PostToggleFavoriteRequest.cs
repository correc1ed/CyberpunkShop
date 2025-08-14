namespace CyberpunkShop.Application.Features.Favorite.Request;

/// <summary>
/// Модель для добавления в избранное.
/// </summary>
public class PostToggleFavoriteRequest
{
	/// <summary>
	/// Id товара.
	/// </summary>
	public Guid productId { get; set; }


	/// <summary>
	/// Id пользователя.
	/// </summary>
	public Guid userId { get; set; }
}
