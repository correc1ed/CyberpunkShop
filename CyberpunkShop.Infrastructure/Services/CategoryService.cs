using CyberpunkShop.Application.Features.Category.Request;
using CyberpunkShop.Application.Features.Category.Response;
using CyberpunkShop.Application.Features.Common;
using CyberpunkShop.Application.Interfaces.Services;

namespace CyberpunkShop.Infrastructure.Services;

public class CategoryService : ICategoryService
{
	public Task<ExecutionResult<GetAllCategoriesAsyncResponse>> GetAllCategoriesAsync()
	{
		throw new NotImplementedException();
	}

	public Task<ExecutionResult<GetProductsByCategoryIdResponse>> GetCategoryProductsByCategoryIdAndParamsAsync(Guid id, GetCategoryProductsByCategoryIdAndParamsRequest request)
	{
		throw new NotImplementedException();
	}
}
