using CyberpunkShop.Application.Features.Common;
using CyberpunkShop.Application.Features.Product.Request;
using CyberpunkShop.Application.Features.Product.Response;
using CyberpunkShop.Application.Interfaces.Services;

namespace CyberpunkShop.Infrastructure.Services;

public class ProductService : IProductService
{
	public Task<ExecutionResult> DeleteProductAsync(Guid id)
	{
		throw new NotImplementedException();
	}

	public Task<ExecutionResult<GetProductDetailsByIdResponse>> GetProductDetailsByIdAsync(Guid id)
	{
		throw new NotImplementedException();
	}

	public Task<ExecutionResult<GetProductsByFilterResponse>> GetProductsByFilterAsync(GetProductsByFilterRequest request)
	{
		throw new NotImplementedException();
	}

	public Task<ExecutionResult> PostCreateProductAsync(PostCreateProductRequest request)
	{
		throw new NotImplementedException();
	}
}
