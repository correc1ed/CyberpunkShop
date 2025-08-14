using CyberpunkShop.Application.Features.Cart.Request;
using CyberpunkShop.Application.Features.Cart.Response;
using CyberpunkShop.Application.Features.Common;

namespace CyberpunkShop.Application.Interfaces.Services;

public interface ICartService
{
	public Task<ExecutionResult<GetCartResponse>> GetCartByUserIdAsync(Guid userId);
	public Task<ExecutionResult> PostAddToCartAsync(PostCartRequest request);
	public Task<ExecutionResult> DeleteFromCartByUserIdAndProductIdAsync(DeleteCartRequest request);
}
