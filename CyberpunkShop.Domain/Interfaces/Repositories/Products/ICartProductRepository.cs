using CyberpunkShop.Domain.Entities.SecondaryEntities;

namespace CyberpunkShop.Domain.Interfaces.Repositories.Product;

/// <summary>
/// Репозиторий для товаров в корзине
/// </summary>
public interface ICartProductRepository
{
	/// <summary>
	/// Вывод товара в корзине по id товара
	/// </summary>
	/// <param name="productId"></param>
	/// <returns></returns>
	public Task<CartProduct> GetCartProductByProductIdAsync(Guid productId);
}
