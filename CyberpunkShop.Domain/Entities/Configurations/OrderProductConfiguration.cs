using CyberpunkShop.Domain.Entities.Abstracts;
using CyberpunkShop.Domain.Entities.SecondaryEntities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CyberpunkShop.Domain.Entities.Configurations;

internal class OrderProductConfiguration : IEntityTypeConfiguration<OrderProduct>
{
	public void Configure(EntityTypeBuilder<OrderProduct> builder)
	{
		builder.HasKey(nameof(BaseEntity.Id));

		builder.Property(nameof(BaseEntity.CreatedAt)).IsRequired();
		builder.Property(nameof(BaseEntity.UpdatedAt));
	}
}
