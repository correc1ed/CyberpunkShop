using CyberpunkShop.API.Controllers.Base;
using CyberpunkShop.Application.Features.Favorite.Request;
using CyberpunkShop.Application.Features.Favorite.Response;
using CyberpunkShop.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CyberpunkShop.API.Controllers;

/// <summary>
/// Контроллер избранного.
/// </summary>
public class FavoriteController : BaseController
{
	/// <summary>
	/// Получение ID товаров из избранного. Получение полных объектов товаров.
	/// </summary>
	/// <param name="userId"></param>
	/// <returns></returns>
	//[Authorize]
	//[HttpGet("{userId}")]
	[HttpGet("{userId}")]
	public async Task<ActionResult<GetFavoriteProductsbyUserIdResponse>> GetFavoriteProductsbyUserIdAsync([FromRoute] Guid userId)
	{
		return Ok();
	}


	/// <summary>
	/// Добавление из избранного.
	/// </summary>
	/// <param name="productId"></param>
	/// <returns></returns>
	//[Authorize]
	[HttpPost]
	public async Task<IActionResult> PostToggleFavoriteAsync([FromBody] PostToggleFavoriteRequest request)
	{
		return Ok();
	}

	/// <summary>
	/// Добавление/удаление из избранного.
	/// </summary>
	/// <param name="productId"></param>
	/// <returns></returns>
	//[Authorize]
	[HttpDelete]
	public async Task<IActionResult> DeleteToggleFavoriteAsync([FromBody] DeleteToggleFavoriteRequest request)
	{
		return Ok();
	}
}
