using CyberpunkShop.Domain.Entities.SecondaryEntities;

namespace CyberpunkShop.Domain.Interfaces.Repositories.Product;

/// <summary>
/// Репозиторий для товаров в заказе
/// </summary>
public interface IOrderProductRepository
{
	/// <summary>
	/// Вывод товара в заказе по id товара
	/// </summary>
	/// <param name="productId"></param>
	/// <returns></returns>
	public Task<OrderProduct> GetOrderProductByProductIdAsync(Guid productId);
}
