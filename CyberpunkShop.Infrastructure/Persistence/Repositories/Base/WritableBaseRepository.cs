using CyberpunkShop.Domain.Interfaces.Repositories.Base;
using CyberpunkShop.Infrastructure.DataAccess;
using Microsoft.EntityFrameworkCore;

namespace CyberpunkShop.Infrastructure.Persistence.Repositories.Base;

/// <summary>
/// Базовый репозиторий для записи
/// </summary>
/// <typeparam name="T"></typeparam>
public class WritableBaseRepository<T> : IWritableBaseRepository<T> where T : class
{
	protected readonly DataContext _context;
	protected readonly DbSet<T> _dbSet;

	public WritableBaseRepository(DataContext context)
	{
		_context = context;
		_dbSet = context.Set<T>();
	}

	/// <summary>
	/// Добавить сущность
	/// </summary>
	/// <param name="entity"></param>
	/// <returns></returns>
	public async Task AddAsync(T entity)
	{
		await _dbSet.AddAsync(entity);
		await _context.SaveChangesAsync();
	}

	/// <summary>
	/// Обновить сущность
	/// </summary>
	/// <param name="entity"></param>
	public void Update(T entity)
	{
		_dbSet.Update(entity);
		_context.SaveChanges();
	}
}
