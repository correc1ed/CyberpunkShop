using CyberpunkShop.Application.Features.Common;
using CyberpunkShop.Application.Features.Product.Request;
using CyberpunkShop.Application.Features.Product.Response;

namespace CyberpunkShop.Application.Interfaces.Services;

public interface IProductService
{
	public Task<ExecutionResult<GetProductsByFilterResponse>> GetProductsByFilterAsync(GetProductsByFilterRequest request);
	public Task<ExecutionResult<GetProductDetailsByIdResponse>> GetProductDetailsByIdAsync(Guid id);
	public Task<ExecutionResult> PostCreateProductAsync(PostCreateProductRequest request);
	public Task<ExecutionResult> DeleteProductAsync(Guid id);
}
