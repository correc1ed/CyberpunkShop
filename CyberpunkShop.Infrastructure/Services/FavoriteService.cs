using CyberpunkShop.Application.Features.Common;
using CyberpunkShop.Application.Features.Favorite.Request;
using CyberpunkShop.Application.Features.Favorite.Response;
using CyberpunkShop.Application.Interfaces.Services;

namespace CyberpunkShop.Infrastructure.Services;

public class FavoriteService : IFavoriteService
{
	public Task<ExecutionResult> DeleteToggleFavoriteAsync(DeleteToggleFavoriteRequest request)
	{
		throw new NotImplementedException();
	}

	public Task<ExecutionResult<GetFavoriteProductsbyUserIdResponse>> GetFavoriteProductsbyUserIdAsync(Guid userId)
	{
		throw new NotImplementedException();
	}

	public Task<ExecutionResult> PostToggleFavoriteAsync(PostToggleFavoriteRequest request)
	{
		throw new NotImplementedException();
	}
}
