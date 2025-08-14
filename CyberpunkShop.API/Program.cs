using CyberpunkShop.API.Extensions;

namespace CyberpunkShop.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

			builder.Services.AddControllers(); // 1. По идее добавил контроллеры. Тут должны дёргаться все контроллеры, унаследованные от Controller

			builder.Services.AddEndpointsApiExplorer(); // 2. ???Добавление эндпоинтов в API???
			builder.Services.AddSwaggerGen(); // 2. Насколько я понял, с помощью данных двух строк добавляю возможность пользоваться сваггером.

			builder.Services.AddDatabaseContext(builder.Configuration); // 4. Добавление датаконтекста бд

			builder.Services.AddServicesAndRepositories();

			var app = builder.Build();

			if (app.Environment.IsDevelopment()) // 2. Так же добавляеться для использования сваггера?
			{
				app.UseSwagger();
				app.UseSwaggerUI();
			}

			app.UseHttpsRedirection(); // 3. Принудительное применение Https (использование перенаправления HTTPS) ???
			app.MapControllers(); // 3. Строка, с помощью которой активируется маршрутизация ???

			app.Run();
		}
    }
}
