using CyberpunkShop.API.Controllers.Base;
using CyberpunkShop.Application.Features.Cart.Request;
using CyberpunkShop.Application.Features.Cart.Response;
using Microsoft.AspNetCore.Mvc;

namespace CyberpunkShop.API.Controllers;

/// <summary>
/// Контроллер корзины.
/// </summary>
public class CartController : BaseController
{
	/// <summary>
	/// Получение корзины пользователя. Расчет total.
	/// </summary>
	/// <returns></returns>
	//[Authorize]
	[HttpGet("{userId}")]
	public async Task<ActionResult<GetCartResponse>> GetCartByUserIdAsync([FromRoute] Guid userId)
	{
		return Ok();
	}

	/// <summary>
	/// Добавление/обновление товара.
	/// </summary>
	/// <param name="request"></param>
	/// <returns></returns>
	//[Authorize]
	[HttpPost]
	public async Task<IActionResult> PostAddToCartAsync([FromBody] PostCartRequest request)
	{
		return Ok();
	}

	/// <summary>
	/// Удаление элемента.
	/// </summary>
	/// <param name="productId"></param>
	/// <returns></returns>
	//[Authorize]
	[HttpDelete]
	public async Task<IActionResult> DeleteFromCartByUserIdAndProductIdAsync([FromBody] DeleteCartRequest request)
	{
		return Ok();
	}
}
