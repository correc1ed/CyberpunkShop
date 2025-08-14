using CyberpunkShop.Application.Features.Favorite.DTOs;

namespace CyberpunkShop.Application.Features.Favorite.Response;

public class GetFavoriteProductsbyUserIdResponse
{
	public IEnumerable<ProductForFavoriteItem> ProductItems { get; set; }
}
