using CyberpunkShop.Domain.Entities;
using CyberpunkShop.Domain.Interfaces.Repositories.Users;
using CyberpunkShop.Infrastructure.DataAccess;
using Microsoft.EntityFrameworkCore;

namespace CyberpunkShop.Infrastructure.Persistence.Repositories.Users;

public class ReadableUserRepository : IReadableUserRepository
{
	protected readonly DataContext _context;
	public ReadableUserRepository(DataContext context)
	{
		_context = context;
	}

	public async Task<User> GetByEmailAsync(string email)
	{
		var result = await _context.Users.FirstOrDefaultAsync(_ => _.Email == email);

		return result;
	}
}
