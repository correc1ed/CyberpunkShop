using CyberpunkShop.Domain.Entities.Abstracts;
using CyberpunkShop.Domain.Entities.SecondaryEntities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CyberpunkShop.Domain.Entities.Configurations;

internal class CartProductConfiguration : IEntityTypeConfiguration<CartProduct>
{
	public void Configure(EntityTypeBuilder<CartProduct> builder)
	{
		builder.HasKey(nameof(BaseEntity.Id));

		builder.Property(nameof(BaseEntity.CreatedAt)).IsRequired();
		builder.Property(nameof(BaseEntity.UpdatedAt));
	}
}
