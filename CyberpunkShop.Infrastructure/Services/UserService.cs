using CyberpunkShop.Application.Features.Common;
using CyberpunkShop.Application.Features.User.Request;
using CyberpunkShop.Application.Features.User.Response;
using CyberpunkShop.Application.Interfaces.Services;
using CyberpunkShop.Domain.Entities;
using CyberpunkShop.Domain.Interfaces.Repositories.Base;
using CyberpunkShop.Domain.Interfaces.Repositories.Users;

namespace CyberpunkShop.Infrastructure.Services;

public class UserService : IUserService
{
	private readonly IReadableBaseRepository<User> _readableUserBaseRepository;
	private readonly IReadableUserRepository _readableUserRepository;

	private readonly IWritableBaseRepository<User> _writableUserBaseRepository;

	public UserService(IReadableBaseRepository<User> readableUserBaseRepository, IReadableUserRepository readableUserRepository, IWritableBaseRepository<User> writableUserBaseRepository)
	{
		_readableUserBaseRepository = readableUserBaseRepository;
		_readableUserRepository = readableUserRepository;

		_writableUserBaseRepository = writableUserBaseRepository;
	}

	public async Task<ExecutionResult<GetProfileByIdResponse>> GetProfileByIdAsync(Guid id)
	{
		var user = await _readableUserBaseRepository.GetByIdAsync(id);

		if (user == null)
		{
			return new ExecutionResult<GetProfileByIdResponse>
			{
				IsSuccess = false,
				ErrorMessage = $"User by id = {id} not found"
			};
		}

		var result = new GetProfileByIdResponse()
		{
			Email = user.Email,
			Address = user.Address,
			FullName = user.FullName
		};

		return new ExecutionResult<GetProfileByIdResponse>
		{
			IsSuccess = true,
			Data = result
		};
	}

	public async Task<ExecutionResult> PostUserLoginAsync(PostUserLoginRequest request)
	{
		if (request is null)
			return new ExecutionResult
			{
				IsSuccess = false,
				ErrorMessage = "Данные введены некорректно"
			};

		var user = await _readableUserRepository.GetByEmailAsync(request.Email);

		if (user == null)
		{
			return new ExecutionResult
			{
				IsSuccess = false,
				ErrorMessage = "Пользователя с данным логином не существует"
			};
		}

		if (PasswordEncryptionService.VerifyPassword(request.Password, user.PasswordHash))
		{
			return new ExecutionResult
			{
				IsSuccess = true
			};
		}
		else
		{
			return new ExecutionResult
			{
				IsSuccess = false,
				ErrorMessage = "Пароль введён неверно"
			};
		}
	}

	public async Task<ExecutionResult> PostUserRegisterAsync(PostUserRegisterRequest request)
	{
		if (request is null)
			return new ExecutionResult
			{
				IsSuccess = false,
				ErrorMessage = "Данные введены некорректно"
			};

		var user = await _readableUserRepository.GetByEmailAsync(request.Email);

		if (user != null)
		{
			return new ExecutionResult
			{
				IsSuccess = false,
				ErrorMessage = "Пользователь с данным логином уже существует."
			};
		}

		var newUser = new User()
		{
			Id = Guid.NewGuid(),
			CreatedAt = DateTime.UtcNow,
			Email = request.Email,
			FullName = request.FullName,
			PasswordHash = PasswordEncryptionService.HashPassword(request.Password),
			Address = request.Address
		};

		await _writableUserBaseRepository.AddAsync(newUser);

		return new ExecutionResult
		{
			IsSuccess = true
		};
	}
}
