using CyberpunkShop.Domain.Entities.SecondaryEntities;
using CyberpunkShop.Domain.Interfaces.Repositories.Product;
using CyberpunkShop.Infrastructure.DataAccess;
using Microsoft.EntityFrameworkCore;

namespace CyberpunkShop.Infrastructure.Persistence.Repositories.Product;

/// <summary>
/// Репозиторий для товаров в корзине
/// </summary>
public class CartProductRepository : ICartProductRepository
{
	protected readonly DataContext _context;

	public CartProductRepository(DataContext context)
	{
		_context = context;
	}

	/// <summary>
	/// Вывод товара в корзине по id товара
	/// </summary>
	/// <param name="productId"></param>
	/// <returns></returns>
	public async Task<CartProduct> GetCartProductByProductIdAsync(Guid productId)
	{
		return await _context.CartProducts.AsNoTracking().FirstOrDefaultAsync(_ => _.ProductId == productId);
	}
}
