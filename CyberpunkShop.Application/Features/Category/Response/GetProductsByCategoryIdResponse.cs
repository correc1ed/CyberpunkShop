using CyberpunkShop.Application.Features.Category.DTOs;

namespace CyberpunkShop.Application.Features.Category.Response;

public class GetProductsByCategoryIdResponse
{
	public IEnumerable<ProductForCategoryItem> Products { get; set; }
}
