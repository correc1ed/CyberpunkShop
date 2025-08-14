namespace CyberpunkShop.Domain.Interfaces.Repositories.Base;

/// <summary>
/// Базовый репозиторий для удалени
/// </summary>
public interface IDeletableBaseRepository<T> where T : class
{
	/// <summary>
	/// Удалить сущность
	/// </summary>
	/// <param name="entity"></param>
	public void Delete(T entity);
}
