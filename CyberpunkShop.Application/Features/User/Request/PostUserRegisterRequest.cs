using System.Text.Json.Serialization;

namespace CyberpunkShop.Application.Features.User.Request;

public class PostUserRegisterRequest
{
	/// <summary>
	/// Почта
	/// </summary>
	public string Email { get; set; }

	/// <summary>
	/// Пароль
	/// </summary>
	public string Password { get; set; }

	/// <summary>
	/// Полное имя
	/// </summary>
	public string FullName { get; set; }

	/// <summary>
	/// Адрес
	/// </summary>
	public string Address { get; set; }
}
