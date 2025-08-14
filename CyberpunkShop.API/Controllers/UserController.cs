using CyberpunkShop.API.Controllers.Base;
using CyberpunkShop.Application.Features.User.Request;
using CyberpunkShop.Application.Features.User.Response;
using CyberpunkShop.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace CyberpunkShop.API.Controllers;

/// <summary>
/// Контроллер пользователя.
/// </summary>
public class UserController : BaseController
{
	private readonly IUserService _userService;

	public UserController(IUserService userService)
	{
		_userService = userService;
	}

	/// <summary>
	/// Получение данных пользователя.
	/// </summary>
	/// <returns>id</returns>
	//[Authorize]
	[HttpGet("{id}")]
	public async Task<ActionResult<GetProfileByIdResponse>> GetProfileByIdAsync([FromRoute] Guid id)
	{
		var result = await _userService.GetProfileByIdAsync(id);

		if (result.IsSuccess)
		{
			return Ok(result.Data);
		}
		else
		{
			return BadRequest(result);
		}
	}

	/// <summary>
	/// Регистрацния пользователя.
	/// </summary>
	/// <param name="request"></param>
	/// <returns></returns>
	[HttpPost]
	public async Task<IActionResult> PostUserRegisterAsync([FromBody] PostUserRegisterRequest request)
	{
		var result = await _userService.PostUserRegisterAsync(request);

		if (result.IsSuccess)
		{
			return Ok();
		}
		else
		{
			return BadRequest(result);
		}
	}

	/// <summary>
	/// Аутентификация пользователя.
	/// </summary>
	/// <param name="request"></param>
	/// <returns></returns>
	[HttpPost]
	public async Task<ActionResult> PostUserLoginAsync([FromBody] PostUserLoginRequest request)
	{
		var result = await _userService.PostUserLoginAsync(request);

		if (result.IsSuccess)
		{
			return Ok();
		}
		else
		{
			return BadRequest(result);
		}
	}
}
