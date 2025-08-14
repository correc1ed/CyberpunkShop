using CyberpunkShop.Application.Features.Common;
using CyberpunkShop.Application.Features.Order.Request;
using CyberpunkShop.Application.Features.Order.Response;

namespace CyberpunkShop.Application.Interfaces.Services;

public interface IOrderService
{
	public Task<ExecutionResult<GetUserOrdersResponse>> GetUserOrdersByUserIdAsync(Guid userId);
	public Task<ExecutionResult<GetOrderDetailsByIdResponse>> GetOrderDetailsByIdAsync(Guid id);
	public Task<ExecutionResult> PostCreateOrderAsync(PostCreateOrderRequest request);
	public Task<ExecutionResult> DeleteOrderByIdAsync(Guid id);
}
