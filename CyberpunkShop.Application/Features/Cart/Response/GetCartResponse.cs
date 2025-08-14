using CyberpunkShop.Application.Features.Cart.DTOs;

namespace CyberpunkShop.Application.Features.Cart.Response;

public class GetCartResponse
{
	/// <summary>
	/// Список товаров.
	/// </summary>
	public IEnumerable<CartItem> Items { get; set; }

	/// <summary>
	/// Суммарная цена товаров в корзине.
	/// </summary>
	public decimal Total { get; set; }
}
