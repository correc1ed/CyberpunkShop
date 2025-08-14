namespace CyberpunkShop.Application.Features.Favorite.Request;

/// <summary>
/// Модель для удаления товара.
/// </summary>
public class DeleteToggleFavoriteRequest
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
