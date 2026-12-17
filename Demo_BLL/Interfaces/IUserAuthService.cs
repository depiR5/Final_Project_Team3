using Demo_BLL.DTOs.Auth;

namespace Demo_BLL.Interfaces;

/// <summary>
/// Shared account service on top of the Users table. Used by customer, owner and admin flows.
/// It only creates/validates the User; what happens after (Customer row, Tenant, ...) belongs to each flow.
/// </summary>
public interface IUserAuthService
{
    Task<AuthResult> RegisterAsync(RegisterUserRequest request, CancellationToken ct = default);
    Task<AuthResult> ValidateCredentialsAsync(string email, string password, CancellationToken ct = default);
    Task<AuthenticatedUser?> GetByIdAsync(Guid userId, CancellationToken ct = default);
    Task<AuthResult> ChangePasswordAsync(Guid userId, string currentPassword, string newPassword, CancellationToken ct = default);
}
