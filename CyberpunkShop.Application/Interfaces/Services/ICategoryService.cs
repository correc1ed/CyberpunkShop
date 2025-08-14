using CyberpunkShop.Application.Features.Category.Request;
using CyberpunkShop.Application.Features.Category.Response;
using CyberpunkShop.Application.Features.Common;

namespace CyberpunkShop.Application.Interfaces.Services;

public interface ICategoryService
{
	public Task<ExecutionResult<GetAllCategoriesAsyncResponse>> GetAllCategoriesAsync();
	public Task<ExecutionResult<GetProductsByCategoryIdResponse>> GetCategoryProductsByCategoryIdAndParamsAsync(Guid id, GetCategoryProductsByCategoryIdAndParamsRequest request);
}
