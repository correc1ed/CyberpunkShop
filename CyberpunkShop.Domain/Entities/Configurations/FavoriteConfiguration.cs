using CyberpunkShop.Domain.Entities.Abstracts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CyberpunkShop.Domain.Entities.Configurations;

internal class FavoriteConfiguration : IEntityTypeConfiguration<Favorite>
{
	public void Configure(EntityTypeBuilder<Favorite> builder)
	{
		builder.HasKey(nameof(BaseEntity.Id));

		builder.Property(nameof(BaseEntity.CreatedAt)).IsRequired();
		builder.Property(nameof(BaseEntity.UpdatedAt));
	}
}
