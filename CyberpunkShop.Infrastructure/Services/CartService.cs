using CyberpunkShop.Application.Features.Cart.Request;
using CyberpunkShop.Application.Features.Cart.Response;
using CyberpunkShop.Application.Features.Common;
using CyberpunkShop.Application.Interfaces.Services;
using CyberpunkShop.Domain.Entities;
using CyberpunkShop.Domain.Interfaces.Repositories.Base;

namespace CyberpunkShop.Infrastructure.Services;

public class CartService : ICartService
{
	private readonly IReadableBaseRepository<Cart> _readableBaseRepository;
	private readonly IWritableBaseRepository<Cart> _writableBaseRepository;
	private readonly IDeletableBaseRepository<Cart> _deletableBaseRepository;

	public CartService(IReadableBaseRepository<Cart> readableBaseRepository, IWritableBaseRepository<Cart> writableBaseRepository, IDeletableBaseRepository<Cart> deletableBaseRepository)
	{
		_readableBaseRepository = readableBaseRepository;
		_writableBaseRepository = writableBaseRepository;
		_deletableBaseRepository = deletableBaseRepository;
	}

	public Task<ExecutionResult> DeleteFromCartByUserIdAndProductIdAsync(DeleteCartRequest request)
	{
		throw new NotImplementedException();
	}

	public Task<ExecutionResult<GetCartResponse>> GetCartByUserIdAsync(Guid userId)
	{
		throw new NotImplementedException();
	}

	public Task<ExecutionResult> PostAddToCartAsync(PostCartRequest request)
	{
		throw new NotImplementedException();
	}
}
