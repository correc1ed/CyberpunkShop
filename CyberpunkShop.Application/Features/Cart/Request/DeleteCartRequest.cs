namespace CyberpunkShop.Application.Features.Cart.Request;

/// <summary>
/// Модель для удаления товара.
/// </summary>
public class DeleteCartRequest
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
