using CyberpunkShop.Application.Features.Common;
using CyberpunkShop.Application.Features.Order.Request;
using CyberpunkShop.Application.Features.Order.Response;
using CyberpunkShop.Application.Interfaces.Services;

namespace CyberpunkShop.Infrastructure.Services;

public class OrderService : IOrderService
{
	public Task<ExecutionResult> DeleteOrderByIdAsync(Guid id)
	{
		throw new NotImplementedException();
	}

	public Task<ExecutionResult<GetOrderDetailsByIdResponse>> GetOrderDetailsByIdAsync(Guid id)
	{
		throw new NotImplementedException();
	}

	public Task<ExecutionResult<GetUserOrdersResponse>> GetUserOrdersByUserIdAsync(Guid userId)
	{
		throw new NotImplementedException();
	}

	public Task<ExecutionResult> PostCreateOrderAsync(PostCreateOrderRequest request)
	{
		throw new NotImplementedException();
	}
}
