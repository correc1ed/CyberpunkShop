using CyberpunkShop.Application.Features.Product.DTOs;

namespace CyberpunkShop.Application.Features.Product.Response;

public class GetProductsByFilterResponse
{
	public IEnumerable<ProductItem> Products { get; set; }
}
