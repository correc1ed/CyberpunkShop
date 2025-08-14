using CyberpunkShop.Application.Features.Category.DTOs;

namespace CyberpunkShop.Application.Features.Category.Request;

/// <summary>
/// Пагинация товара.
/// </summary>
public class GetCategoryProductsByCategoryIdAndParamsRequest
{
	/// <summary>
	/// Параматеры пагинации товара.
	/// </summary>
	public PaginationParams pagination { get; set; }
}
