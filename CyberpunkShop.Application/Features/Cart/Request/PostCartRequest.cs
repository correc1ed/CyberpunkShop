namespace CyberpunkShop.Application.Features.Cart.Request;

/// <summary>
/// Модель для добавления товара.
/// </summary>
public class PostCartRequest
{
	/// <summary>
	/// Id пользователя.
	/// </summary>
	public Guid userId { get; set; }

	/// <summary>
	/// Id товара.
	/// </summary>
	public Guid productId { get; set; }
}
