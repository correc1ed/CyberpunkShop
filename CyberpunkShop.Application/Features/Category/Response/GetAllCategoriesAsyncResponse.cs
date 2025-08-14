using CyberpunkShop.Application.Features.Category.DTOs;

namespace CyberpunkShop.Application.Features.Category.Response;

public class GetAllCategoriesAsyncResponse
{
	public IEnumerable<CategoryItem> Categories { get; set; }
}
