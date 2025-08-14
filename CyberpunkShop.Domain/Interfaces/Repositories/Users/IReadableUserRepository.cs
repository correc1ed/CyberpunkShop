using CyberpunkShop.Domain.Entities;

namespace CyberpunkShop.Domain.Interfaces.Repositories.Users;

public interface IReadableUserRepository
{
	public Task<User> GetByEmailAsync(string email);
}
