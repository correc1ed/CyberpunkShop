using CyberpunkShop.Domain.Entities;
using CyberpunkShop.Domain.Entities.SecondaryEntities;
using Microsoft.EntityFrameworkCore;

namespace CyberpunkShop.Infrastructure.DataAccess;

public class DataContext : DbContext
{
	/// <summary>
	/// Коллекция корзин
	/// </summary>
	public DbSet<Cart> Carts { get; set; }

	/// <summary>
	/// Коллекция категорий
	/// </summary>
	public DbSet<Category> Categories { get; set; }

	/// <summary>
	/// Коллекция избранного
	/// </summary>
	public DbSet<Favorite> Favorites { get; set; }

	/// <summary>
	/// Коллекция заказов
	/// </summary>
	public DbSet<Order> Orders { get; set; }

	/// <summary>
	/// Коллекция товаров
	/// </summary>
	public DbSet<Product> Products { get; set; }

	/// <summary>
	/// Коллекция пользователей
	/// </summary>
	public DbSet<User> Users { get; set; }

	/// <summary>
	/// Коллекция товаров в корзине
	/// </summary>
	public DbSet<CartProduct> CartProducts { get; set; }

	/// <summary>
	/// Коллекция товаров в заказе
	/// </summary>
	public DbSet<OrderProduct> OrderProducts { get; set; }

	/// <summary>
	/// Конструктор для датаконтекста
	/// </summary>
	/// <param name="options"></param>
	public DataContext(DbContextOptions options) : base(options)
	{ }
	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		modelBuilder.ApplyConfigurationsFromAssembly(typeof(DataContext).Assembly);
	}
}
