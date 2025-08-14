namespace CyberpunkShop.Application.Features.Cart.DTOs;

public class CartItem
{
	/// <summary>
	/// Id товара.
	/// </summary>
	public Guid ProductId { get; set; }

	/// <summary>
	/// Название.
	/// </summary>
	public string Name { get; set; }

	/// <summary>
	/// Цена.
	/// </summary>
	public decimal Price { get; set; }

	/// <summary>
	/// Количество.
	/// </summary>
	public int Quantity { get; set; }
}
