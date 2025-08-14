using CyberpunkShop.API.Controllers.Base;
using CyberpunkShop.Application.Features.Product.Request;
using CyberpunkShop.Application.Features.Product.Response;
using CyberpunkShop.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CyberpunkShop.API.Controllers;

/// <summary>
/// Контроллер товара.
/// </summary>
public class ProductController : BaseController
{
	/// <summary>
	/// Вывод списка товаров по фильтру.
	/// </summary>
	/// <param name="request"></param>
	/// <returns></returns>
	[HttpGet]
	public async Task<ActionResult<GetProductsByFilterResponse>> GetProductsByFilterAsync(
		[FromBody] GetProductsByFilterRequest request)
	{
		return Ok();
	}

	/// <summary>
	/// Вывод деталей товара по id.
	/// </summary>
	/// <param name="id"></param>
	/// <returns></returns>
	[HttpGet("{id}")]
	public async Task<ActionResult<GetProductDetailsByIdResponse>> GetProductDetailsByIdAsync([FromRoute]Guid id)
	{
		return Ok();
	}

	/// <summary>
	/// Создание товара.
	/// </summary>
	/// <param name="request"></param>
	/// <returns></returns>
	//[Authorize(Roles = "Admin")]
	[HttpPost]
	public async Task<ActionResult> PostCreateProductAsync([FromBody] PostCreateProductRequest request)
	{
		return Created();
	}

	/// <summary>
	/// Удаление товара.
	/// </summary>
	/// <param name="id"></param>
	/// <returns></returns>
	//[Authorize(Roles = "Admin")]
	[HttpDelete("{id}")]
	public async Task<IActionResult> DeleteProductAsync(Guid id)
	{
		return Ok();
	}
}
