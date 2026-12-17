using Demo_BLL.DTOs;
using Demo_BLL.Interfaces;
using Demo_DAL.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Demo_BLL.Services
{
    /// <summary>Business rules for creating, authenticating and maintaining owner accounts.</summary>
    internal class OwnerAccountService : IOwnerAccountService
    {
        private const string ActiveStatus = "Active";
        private const string DuplicateEmailMessage = "An account with this email already exists. Try signing in instead.";

        // Verified against when the email is unknown so response time doesn't reveal which emails exist.
        private static readonly string DummyHash =
            new PasswordHasher<User>().HashPassword(new User(), Guid.NewGuid().ToString("N"));

        private readonly IUserRepository _users;
        private readonly IPasswordHasher<User> _hasher;

        public OwnerAccountService(IUserRepository users, IPasswordHasher<User> hasher)
        {
            _users = users;
            _hasher = hasher;
        }

        public async Task<AuthResult> SignUpAsync(OwnerSignUpRequest request, CancellationToken cancellationToken = default)
        {
            var errors = new Dictionary<string, string>();

            var fullName = (request.FullName ?? string.Empty).Trim();
            var email = InputRules.NormalizeEmail(request.Email);
            var confirmEmail = InputRules.NormalizeEmail(request.ConfirmEmail);
            var phone = InputRules.NormalizePhone(request.Phone);
            var password = request.Password ?? string.Empty;

            if (fullName.Length == 0)
                errors["FullName"] = "Enter your full name";
            else if (fullName.Length > InputRules.MaxFullNameLength)
                errors["FullName"] = $"Use at most {InputRules.MaxFullNameLength} characters";

            if (!InputRules.Phone.IsMatch(phone))
                errors["Phone"] = "Enter an Egyptian mobile number, for example 01012345678";

            if (!InputRules.IsValidEmail(email) || email.Length > InputRules.MaxEmailLength)
                errors["Email"] = "Enter a valid email address";
            else if (!string.Equals(email, confirmEmail, StringComparison.Ordinal))
                errors["ConfirmEmail"] = "Email addresses do not match";

            if (password.Length < InputRules.MinPasswordLength)
                errors["Password"] = $"Use at least {InputRules.MinPasswordLength} characters";
            else if (password.Length > InputRules.MaxPasswordLength)
                errors["Password"] = $"Use at most {InputRules.MaxPasswordLength} characters";

            if (!request.AcceptedTerms)
                errors["AcceptedTerms"] = "Agree to the Terms and Privacy Notice to continue";

            if (errors.Count > 0)
                return AuthResult.Fail(errors);

            if (await _users.EmailExistsAsync(email, cancellationToken))
                return AuthResult.Fail("Email", DuplicateEmailMessage);

            var user = new User
            {
                Email = email,
                FullName = fullName,
                Phone = phone,
                EmailConfirmed = false,
                IsPlatformAdmin = false,
                Status = ActiveStatus,
                CreatedAtUtc = DateTime.UtcNow
            };
            user.PasswordHash = _hasher.HashPassword(user, password);

            try
            {
                await _users.AddAsync(user, cancellationToken);
            }
            catch (DbUpdateException)
            {
                // Two sign-ups racing for the same email: the unique index on Users.Email is the final guard.
                if (await _users.EmailExistsAsync(email, cancellationToken))
                    return AuthResult.Fail("Email", DuplicateEmailMessage);
                throw;
            }

            return AuthResult.Success(new AuthenticatedOwner(user.Id, user.FullName, user.Email));
        }

        public async Task<AuthResult> SignInAsync(OwnerSignInRequest request, CancellationToken cancellationToken = default)
        {
            var errors = new Dictionary<string, string>();
            var email = InputRules.NormalizeEmail(request.Email);
            var password = request.Password ?? string.Empty;

            if (email.Length == 0)
                errors["Email"] = "Enter your email address";
            else if (!InputRules.IsValidEmail(email))
                errors["Email"] = "Enter a valid email address";

            if (password.Length == 0)
                errors["Password"] = "Enter your password";

            if (errors.Count > 0)
                return AuthResult.Fail(errors);

            // Oversized input can't be a valid password; reject without paying for a hash.
            if (password.Length > InputRules.MaxPasswordLength || email.Length > InputRules.MaxEmailLength)
                return InvalidCredentials();

            var user = await _users.GetByEmailAsync(email, cancellationToken);
            if (user is null)
            {
                _hasher.VerifyHashedPassword(new User(), DummyHash, password);
                return InvalidCredentials();
            }

            var verification = _hasher.VerifyHashedPassword(user, user.PasswordHash, password);
            // Platform Admin accounts must authenticate only through the dedicated admin sign-in flow.
            if (verification == PasswordVerificationResult.Failed || user.IsPlatformAdmin)
                return InvalidCredentials();

            if (!string.Equals(user.Status, ActiveStatus, StringComparison.Ordinal))
                return AuthResult.Fail(AuthResult.GeneralKey, "This account is not active. Please contact support.");

            if (verification == PasswordVerificationResult.SuccessRehashNeeded)
            {
                user.PasswordHash = _hasher.HashPassword(user, password);
                await _users.UpdateAsync(user, cancellationToken);
            }

            return AuthResult.Success(new AuthenticatedOwner(user.Id, user.FullName, user.Email));
        }

        public async Task<OwnerProfileDto?> GetProfileAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            var user = await _users.GetByIdAsync(userId, cancellationToken);
            return user is null ? null : new OwnerProfileDto(user.FullName, user.Phone, user.Email);
        }

        public async Task<AuthResult> UpdateProfileAsync(Guid userId, UpdateOwnerProfileRequest request, CancellationToken cancellationToken = default)
        {
            var user = await _users.GetByIdAsync(userId, cancellationToken);
            if (user is null)
                return AuthResult.Fail(AuthResult.GeneralKey, "Account not found.");

            var errors = new Dictionary<string, string>();
            var fullName = (request.FullName ?? string.Empty).Trim();
            var phone = InputRules.NormalizePhone(request.Phone);
            var email = InputRules.NormalizeEmail(request.Email);

            if (fullName.Length == 0)
                errors["FullName"] = "Enter your full name";
            else if (fullName.Length > InputRules.MaxFullNameLength)
                errors["FullName"] = $"Use at most {InputRules.MaxFullNameLength} characters";

            // The design's account form does not mark the phone as required, but a value must be a valid number.
            if (phone.Length > 0 && !InputRules.Phone.IsMatch(phone))
                errors["Phone"] = "Enter an Egyptian mobile number, for example 01012345678";

            if (!InputRules.IsValidEmail(email) || email.Length > InputRules.MaxEmailLength)
                errors["Email"] = "Enter a valid email address";

            if (errors.Count > 0)
                return AuthResult.Fail(errors);

            if (!string.Equals(email, user.Email, StringComparison.Ordinal)
                && await _users.EmailExistsAsync(email, cancellationToken))
                return AuthResult.Fail("Email", DuplicateEmailMessage);

            user.FullName = fullName;
            user.Phone = phone.Length == 0 ? null : phone;
            user.Email = email;

            try
            {
                await _users.UpdateAsync(user, cancellationToken);
            }
            catch (DbUpdateException)
            {
                // Another account took the email between the check and the save.
                return AuthResult.Fail("Email", DuplicateEmailMessage);
            }

            return AuthResult.Success(new AuthenticatedOwner(user.Id, user.FullName, user.Email));
        }

        public async Task<OperationResult> ChangePasswordAsync(Guid userId, ChangePasswordRequest request, CancellationToken cancellationToken = default)
        {
            var user = await _users.GetByIdAsync(userId, cancellationToken);
            if (user is null)
                return OperationResult.Fail(OperationResult.GeneralKey, "Account not found.");

            var errors = new Dictionary<string, string>();
            var current = request.CurrentPassword ?? string.Empty;
            var next = request.NewPassword ?? string.Empty;

            if (current.Length == 0)
                errors["CurrentPassword"] = "Enter your current password";

            if (next.Length < InputRules.MinPasswordLength)
                errors["NewPassword"] = $"Use at least {InputRules.MinPasswordLength} characters";
            else if (next.Length > InputRules.MaxPasswordLength)
                errors["NewPassword"] = $"Use at most {InputRules.MaxPasswordLength} characters";

            if (errors.Count > 0)
                return OperationResult.Fail(errors);

            if (current.Length > InputRules.MaxPasswordLength
                || _hasher.VerifyHashedPassword(user, user.PasswordHash, current) == PasswordVerificationResult.Failed)
                return OperationResult.Fail("CurrentPassword", "Your current password is incorrect");

            user.PasswordHash = _hasher.HashPassword(user, next);
            await _users.UpdateAsync(user, cancellationToken);
            return OperationResult.Ok();
        }

        private static AuthResult InvalidCredentials() =>
            AuthResult.Fail(AuthResult.GeneralKey, "Incorrect email or password.");
    }
}
