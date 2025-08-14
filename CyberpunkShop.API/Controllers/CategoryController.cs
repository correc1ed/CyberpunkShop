using CyberpunkShop.API.Controllers.Base;
using CyberpunkShop.Application.Features.Category.Request;
using CyberpunkShop.Application.Features.Category.Response;
using Microsoft.AspNetCore.Mvc;

namespace CyberpunkShop.API.Controllers;

/// <summary>
/// Контроллер корзины.
/// </summary>
public class CategoryController : BaseController
{
	/// <summary>
	/// Возврат всех категорий.
	/// </summary>
	/// <returns></returns>
	[HttpGet]
	public async Task<ActionResult<GetAllCategoriesAsyncResponse>> GetAllCategoriesAsync()
	{
		return Ok();
	}

	/// <summary>
	/// Товары категории с пагинацией.
	/// </summary>
	/// <param name="id"></param>
	/// <param name="request"></param>
	/// <returns></returns>
	[HttpGet("{id}")]
	public async Task<ActionResult<GetProductsByCategoryIdResponse>> GetCategoryProductsByCategoryIdAndParamsAsync([FromRoute] Guid id, [FromBody] GetCategoryProductsByCategoryIdAndParamsRequest request)
	{
		return Ok();
	}
}
