using CyberpunkShop.API.Controllers.Base;
using CyberpunkShop.Application.Features.Order.Request;
using CyberpunkShop.Application.Features.Order.Response;
using Microsoft.AspNetCore.Mvc;

namespace CyberpunkShop.API.Controllers;

/// <summary>
/// Контроллер заказа.
/// </summary>
public class OrderController : BaseController
{
	/// <summary>
	/// Вывод списка заказов пользователя по userId
	/// </summary>
	/// <param name="userId"></param>
	/// <returns></returns>
	//[Authorize]
	[HttpGet("{userId}")]
	public async Task<ActionResult<GetUserOrdersResponse>> GetUserOrdersByUserIdAsync([FromRoute] Guid userId)
	{
		return Ok();
	}

	/// <summary>
	/// Вывод деталей заказа по id
	/// </summary>
	/// <param name="id"></param>
	/// <returns></returns>
	//[Authorize]
	[HttpGet("{id}")]
	public async Task<ActionResult<GetOrderDetailsByIdResponse>> GetOrderDetailsByIdAsync([FromRoute] Guid id)
	{
		return Ok();
	}

	/// <summary>
	/// Создание заказа из корзины.
	/// </summary>
	/// <param name="request"></param>
	/// <returns></returns>
	//[Authorize]
	[HttpPost]
	public async Task<ActionResult> PostCreateOrderAsync([FromBody] PostCreateOrderRequest request)
	{
		return Ok();
	}

	/// <summary>
	/// Создание заказа из корзины.
	/// </summary>
	/// <param name="request"></param>
	/// <returns></returns>
	//[Authorize]
	[HttpDelete("{id}")]
	public async Task<IActionResult> DeleteOrderByIdAsync([FromRoute] Guid id)
	{
		return Ok();
	}
}
