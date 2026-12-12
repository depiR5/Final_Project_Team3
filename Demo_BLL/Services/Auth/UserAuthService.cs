using System.Net.Mail;
using Demo_BLL.DTOs.Auth;
using Demo_BLL.Interfaces;
using Demo_DAL.Contexts;
using Demo_DAL.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Demo_BLL.Services.Auth;

internal sealed class UserAuthService : IUserAuthService
{
    public const int MinPasswordLength = 8;
    private const string InvalidLogin = "البريد الإلكتروني أو كلمة المرور غير صحيحة.";

    private readonly AppDbContext _db;
    private readonly IPasswordHasher<User> _hasher;

    public UserAuthService(AppDbContext db, IPasswordHasher<User> hasher)
    {
        _db = db;
        _hasher = hasher;
    }

    public async Task<AuthResult> RegisterAsync(RegisterUserRequest request, CancellationToken ct = default)
    {
        var email = NormalizeEmail(request.Email);

        if (!IsValidEmail(email))
            return AuthResult.Fail("البريد الإلكتروني غير صالح.");
        if (string.IsNullOrWhiteSpace(request.FullName))
            return AuthResult.Fail("الاسم مطلوب.");
        if (string.IsNullOrEmpty(request.Password) || request.Password.Length < MinPasswordLength)
            return AuthResult.Fail($"كلمة المرور لازم تكون {MinPasswordLength} حروف على الأقل.");

        if (await _db.Users.AnyAsync(u => u.Email == email, ct))
            return AuthResult.Fail("البريد الإلكتروني مسجل بالفعل.");

        var user = new User
        {
            Email = email,
            FullName = request.FullName.Trim(),
            Phone = string.IsNullOrWhiteSpace(request.Phone) ? null : request.Phone.Trim(),
            Status = "Active",
            CreatedAtUtc = DateTime.UtcNow,
            PasswordHash = string.Empty
        };
        user.PasswordHash = _hasher.HashPassword(user, request.Password);

        _db.Users.Add(user);
        try
        {
            await _db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException)
        {
            // Two sign-ups with the same email at the same time: the unique index wins.
            _db.Entry(user).State = EntityState.Detached;
            if (await _db.Users.AnyAsync(u => u.Email == email, ct))
                return AuthResult.Fail("البريد الإلكتروني مسجل بالفعل.");
            throw;
        }

        return AuthResult.Success(ToDto(user));
    }

    public async Task<AuthResult> ValidateCredentialsAsync(string email, string password, CancellationToken ct = default)
    {
        var normalized = NormalizeEmail(email);
        if (normalized.Length == 0 || string.IsNullOrEmpty(password))
            return AuthResult.Fail(InvalidLogin);

        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == normalized, ct);
        if (user is null)
            return AuthResult.Fail(InvalidLogin);

        var verification = _hasher.VerifyHashedPassword(user, user.PasswordHash, password);
        if (verification == PasswordVerificationResult.Failed)
            return AuthResult.Fail(InvalidLogin);

        // Checked after the password so the message does not reveal account state to a guesser.
        if (user.Status != "Active")
            return AuthResult.Fail("الحساب غير نشط. تواصل مع الدعم.");

        if (verification == PasswordVerificationResult.SuccessRehashNeeded)
        {
            user.PasswordHash = _hasher.HashPassword(user, password);
            await _db.SaveChangesAsync(ct);
        }

        return AuthResult.Success(ToDto(user));
    }

    public async Task<AuthenticatedUser?> GetByIdAsync(Guid userId, CancellationToken ct = default)
    {
        var user = await _db.Users.AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == userId && u.Status == "Active", ct);
        return user is null ? null : ToDto(user);
    }

    public async Task<AuthResult> ChangePasswordAsync(Guid userId, string currentPassword, string newPassword, CancellationToken ct = default)
    {
        if (string.IsNullOrEmpty(newPassword) || newPassword.Length < MinPasswordLength)
            return AuthResult.Fail($"كلمة المرور الجديدة لازم تكون {MinPasswordLength} حروف على الأقل.");

        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId && u.Status == "Active", ct);
        if (user is null)
            return AuthResult.Fail("الحساب غير موجود.");

        if (_hasher.VerifyHashedPassword(user, user.PasswordHash, currentPassword ?? string.Empty) == PasswordVerificationResult.Failed)
            return AuthResult.Fail("كلمة المرور الحالية غير صحيحة.");

        user.PasswordHash = _hasher.HashPassword(user, newPassword);
        await _db.SaveChangesAsync(ct);
        return AuthResult.Success(ToDto(user));
    }

    private static string NormalizeEmail(string? email) => (email ?? string.Empty).Trim().ToLowerInvariant();

    private static bool IsValidEmail(string email) =>
        email.Length is > 0 and <= 256 && MailAddress.TryCreate(email, out var addr) && addr.Address == email;

    private static AuthenticatedUser ToDto(User u) => new(u.Id, u.Email, u.FullName, u.IsPlatformAdmin);
}
