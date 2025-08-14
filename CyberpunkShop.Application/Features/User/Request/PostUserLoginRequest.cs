namespace CyberpunkShop.Application.Features.User.Request;

public class PostUserLoginRequest
{
	/// <summary>
	/// Почта
	/// </summary>
	public string Email { get; set; }

	/// <summary>
	/// Пароль
	/// </summary>
	public string Password { get; set; }
}
