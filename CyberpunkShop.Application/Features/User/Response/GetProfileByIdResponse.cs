namespace CyberpunkShop.Application.Features.User.Response;

public class GetProfileByIdResponse
{
	/// <summary>
	/// Почта
	/// </summary>
	public string Email { get; set; }

	/// <summary>
	/// Полное имя
	/// </summary>
	public string FullName { get; set; }

	/// <summary>
	/// Адрес
	/// </summary>
	public string Address { get; set; }
}
