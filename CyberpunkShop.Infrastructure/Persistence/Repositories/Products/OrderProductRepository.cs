using CyberpunkShop.Domain.Entities.SecondaryEntities;
using CyberpunkShop.Domain.Interfaces.Repositories.Product;
using CyberpunkShop.Infrastructure.DataAccess;
using Microsoft.EntityFrameworkCore;

namespace CyberpunkShop.Infrastructure.Persistence.Repositories.Product;

/// <summary>
/// Репозиторий для товаров в заказе
/// </summary>
public class OrderProductRepository : IOrderProductRepository
{
	protected readonly DataContext _context;

	public OrderProductRepository(DataContext context)
	{
		_context = context;
	}

	/// <summary>
	/// Вывод товара в заказе по id товара
	/// </summary>
	/// <param name="productId"></param>
	/// <returns></returns>
	public async Task<OrderProduct> GetOrderProductByProductIdAsync(Guid productId)
	{
		return await _context.OrderProducts.AsNoTracking().FirstOrDefaultAsync(_ => _.ProductId == productId);
	}
}
