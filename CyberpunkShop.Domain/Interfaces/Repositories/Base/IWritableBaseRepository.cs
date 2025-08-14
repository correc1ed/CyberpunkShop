namespace CyberpunkShop.Domain.Interfaces.Repositories.Base;

/// <summary>
/// Базовый репозиторий для записи
/// </summary>
/// <typeparam name="T"></typeparam>
public interface IWritableBaseRepository<T> where T : class
{
	/// <summary>
	/// Добавить сущность
	/// </summary>
	/// <param name="entity"></param>
	/// <returns></returns>
	public Task AddAsync(T entity);

	/// <summary>
	/// Обновить сущность
	/// </summary>
	/// <param name="entity"></param>
	public void Update(T entity);
}
