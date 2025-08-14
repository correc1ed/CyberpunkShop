using CyberpunkShop.Domain.Entities.Abstracts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CyberpunkShop.Domain.Entities.Configurations;
internal class UserConfiguration : IEntityTypeConfiguration<User>
{
	public void Configure(EntityTypeBuilder<User> builder)
	{
		builder.HasKey(nameof(BaseEntity.Id));

		builder.Property(nameof(BaseEntity.CreatedAt)).IsRequired();
		builder.Property(nameof(BaseEntity.UpdatedAt));

		// builder.Property(nameof(BaseEntity.CreatedAt)).HasDefaultValueSql("timezone('utc', CURRENT_TIMESTAMP)");

		builder.HasData(
			new User
			{
				Id = Guid.Parse("1db76395-183b-4582-b55e-7e9a91778651"),
				FullName = "admin",
				Email = "admin@admin.com",
				Address = "admin address",
				PasswordHash = "5GdobIyYcZyYgDHpajTBEnEXG9UvjknIT6eRbEUFf4Y6PpjoysegWvTp8gGcgQC/",
				CreatedAt = new DateTime(2022, 1, 1, 0, 0, 0, DateTimeKind.Utc)
			}
			);
	}
}
