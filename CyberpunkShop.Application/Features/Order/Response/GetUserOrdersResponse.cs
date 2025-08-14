using CyberpunkShop.Application.Features.Order.DTOs;

namespace CyberpunkShop.Application.Features.Order.Response;

public class GetUserOrdersResponse
{
	public IEnumerable<OrderItem> Orders { get; set; }
}
