using CyberpunkShop.Application.Features.Common;
using CyberpunkShop.Application.Features.Favorite.Request;
using CyberpunkShop.Application.Features.Favorite.Response;

namespace CyberpunkShop.Application.Interfaces.Services;

public interface IFavoriteService
{
	public Task<ExecutionResult<GetFavoriteProductsbyUserIdResponse>> GetFavoriteProductsbyUserIdAsync(Guid userId);
	public Task<ExecutionResult> PostToggleFavoriteAsync(PostToggleFavoriteRequest request);
	public Task<ExecutionResult> DeleteToggleFavoriteAsync(DeleteToggleFavoriteRequest request);
}
