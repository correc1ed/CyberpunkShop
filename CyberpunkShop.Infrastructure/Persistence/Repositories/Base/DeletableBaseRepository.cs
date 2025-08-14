using CyberpunkShop.Domain.Interfaces.Repositories.Base;
using CyberpunkShop.Infrastructure.DataAccess;
using Microsoft.EntityFrameworkCore;

namespace CyberpunkShop.Infrastructure.Persistence.Repositories.Base;

/// <summary>
/// Базовый репозиторий для удалени
/// </summary>
public class DeletableBaseRepository<T> : IDeletableBaseRepository<T> where T : class
{
	protected readonly DataContext _context;
	protected readonly DbSet<T> _dbSet;

	public DeletableBaseRepository(DataContext context)
	{
		_context = context;
		_dbSet = context.Set<T>();
	}

	/// <summary>
	/// Удалить сущность
	/// </summary>
	/// <param name="entity"></param>
	public void Delete(T entity)
	{
		_dbSet.Remove(entity);
		_context.SaveChanges();
	}
}
