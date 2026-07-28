using EmployeeHub.Shared.Result;

namespace EmployeeHub.Application.Common.Interfaces;

public interface IAuthService
{
    Task<Result<string>> LoginAsync(string email, string password, CancellationToken cancellationToken = default);
    Task<Result<string>> RefreshTokenAsync(string refreshToken, CancellationToken cancellationToken = default);
}
