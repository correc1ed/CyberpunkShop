namespace CyberpunkShop.Domain.Interfaces.Repositories.Base;

/// <summary>
/// Базовый репозиторий для чтения
/// </summary>
public interface IReadableBaseRepository<T> where T : class
{
	/// <summary>
	/// Вывести все сущности
	/// </summary>
	/// <returns></returns>
	public Task<IEnumerable<T>> GetAllAsync();

	/// <summary>
	/// Вывести сущность по Id
	/// </summary>
	/// <param name="id"></param>
	/// <returns></returns>
	public Task<T> GetByIdAsync(Guid id);
}
