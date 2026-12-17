using Demo_BLL.DTOs;

namespace Demo_BLL.Interfaces
{
    public interface IOwnerAccountService
    {
        Task<AuthResult> SignUpAsync(OwnerSignUpRequest request, CancellationToken cancellationToken = default);

        Task<AuthResult> SignInAsync(OwnerSignInRequest request, CancellationToken cancellationToken = default);

        Task<OwnerProfileDto?> GetProfileAsync(Guid userId, CancellationToken cancellationToken = default);

        /// <summary>Updates name, phone and email. On success the returned owner carries the new claims data.</summary>
        Task<AuthResult> UpdateProfileAsync(Guid userId, UpdateOwnerProfileRequest request, CancellationToken cancellationToken = default);

        Task<OperationResult> ChangePasswordAsync(Guid userId, ChangePasswordRequest request, CancellationToken cancellationToken = default);
    }
}
