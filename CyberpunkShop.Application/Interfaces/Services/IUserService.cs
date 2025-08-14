using CyberpunkShop.Application.Features.Common;
using CyberpunkShop.Application.Features.User.Request;
using CyberpunkShop.Application.Features.User.Response;

namespace CyberpunkShop.Application.Interfaces.Services;

public interface IUserService
{
	public Task<ExecutionResult<GetProfileByIdResponse>> GetProfileByIdAsync(Guid id);
	public Task<ExecutionResult> PostUserRegisterAsync(PostUserRegisterRequest request);
	public Task<ExecutionResult> PostUserLoginAsync(PostUserLoginRequest request);
}
