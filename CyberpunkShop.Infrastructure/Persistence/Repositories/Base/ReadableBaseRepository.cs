using CyberpunkShop.Domain.Interfaces.Repositories.Base;
using CyberpunkShop.Infrastructure.DataAccess;
using Microsoft.EntityFrameworkCore;

namespace CyberpunkShop.Infrastructure.Persistence.Repositories.Base;

/// <summary>
/// Базовый репозиторий для чтения
/// </summary>
public class ReadableBaseRepository<T> : IReadableBaseRepository<T> where T : class
{
	protected readonly DataContext _context;
	protected readonly DbSet<T> _dbSet;

	public ReadableBaseRepository(DataContext context)
	{
		_context = context;
		_dbSet = context.Set<T>();
	}

	/// <summary>
	/// Вывести все сущности
	/// </summary>
	/// <returns></returns>
	public async Task<IEnumerable<T>> GetAllAsync()
	{
		return await _dbSet.AsNoTracking().ToListAsync();
	}

	/// <summary>
	/// Вывести сущность по Id
	/// </summary>
	/// <param name="id"></param>
	/// <returns></returns>
	public async Task<T> GetByIdAsync(Guid id)
	{
		return await _dbSet.FindAsync(id);
	}
}
