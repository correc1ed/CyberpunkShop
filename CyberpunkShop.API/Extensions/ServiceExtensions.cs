using CyberpunkShop.Application.Interfaces.Services;
using CyberpunkShop.Domain.Entities;
using CyberpunkShop.Domain.Interfaces.Repositories.Base;
using CyberpunkShop.Domain.Interfaces.Repositories.Product;
using CyberpunkShop.Domain.Interfaces.Repositories.Users;
using CyberpunkShop.Infrastructure.DataAccess;
using CyberpunkShop.Infrastructure.Persistence.Repositories.Base;
using CyberpunkShop.Infrastructure.Persistence.Repositories.Product;
using CyberpunkShop.Infrastructure.Persistence.Repositories.Users;
using CyberpunkShop.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;

namespace CyberpunkShop.API.Extensions;

public static class ServiceExtensions
{
	public static void AddDatabaseContext(this IServiceCollection services, IConfiguration configuration)
	{
		services.AddDbContext<DataContext>(options =>
			options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));
	}
	public static IServiceCollection AddServicesAndRepositories(this IServiceCollection services)
	{
		services.AddScoped<IUserService, UserService>();
		services.AddScoped<IProductService, ProductService>();
		services.AddScoped<IOrderService, OrderService>();
		services.AddScoped<IFavoriteService, FavoriteService>();
		services.AddScoped<ICategoryService, CategoryService>();
		services.AddScoped<ICartService, CartService>();

		services.AddScoped<IReadableBaseRepository<User>, ReadableBaseRepository<User>>();
		services.AddScoped<IWritableBaseRepository<User>, WritableBaseRepository<User>>();
		services.AddScoped<IDeletableBaseRepository<User>, DeletableBaseRepository<User>>();

		services.AddScoped<IReadableBaseRepository<Product>, ReadableBaseRepository<Product>>();
		services.AddScoped<IWritableBaseRepository<Product>, WritableBaseRepository<Product>>();
		services.AddScoped<IDeletableBaseRepository<Product>, DeletableBaseRepository<Product>>();

		services.AddScoped<IReadableBaseRepository<Order>, ReadableBaseRepository<Order>>();
		services.AddScoped<IWritableBaseRepository<Order>, WritableBaseRepository<Order>>();
		services.AddScoped<IDeletableBaseRepository<Order>, DeletableBaseRepository<Order>>();

		services.AddScoped<IReadableBaseRepository<Favorite>, ReadableBaseRepository<Favorite>>();
		services.AddScoped<IWritableBaseRepository<Favorite>, WritableBaseRepository<Favorite>>();
		services.AddScoped<IDeletableBaseRepository<Favorite>, DeletableBaseRepository<Favorite>>();

		services.AddScoped<IReadableBaseRepository<Category>, ReadableBaseRepository<Category>>();
		services.AddScoped<IWritableBaseRepository<Category>, WritableBaseRepository<Category>>();
		services.AddScoped<IDeletableBaseRepository<Category>, DeletableBaseRepository<Category>>();

		services.AddScoped<IReadableBaseRepository<Cart>, ReadableBaseRepository<Cart>>();
		services.AddScoped<IWritableBaseRepository<Cart>, WritableBaseRepository<Cart>>();
		services.AddScoped<IDeletableBaseRepository<Cart>, DeletableBaseRepository<Cart>>();

		services.AddScoped<IReadableUserRepository, ReadableUserRepository>();
		services.AddScoped<IOrderProductRepository, OrderProductRepository>();
		services.AddScoped<ICartProductRepository, CartProductRepository>();

		return services;
	}
}