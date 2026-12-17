namespace Demo_BLL.DTOs.Auth;

public sealed record RegisterUserRequest(string Email, string Password, string FullName, string? Phone);

public sealed record AuthenticatedUser(Guid Id, string Email, string FullName, bool IsPlatformAdmin);

public sealed class AuthResult
{
    public bool Succeeded { get; private init; }
    public AuthenticatedUser? User { get; private init; }
    public string? Error { get; private init; }

    public static AuthResult Success(AuthenticatedUser user) => new() { Succeeded = true, User = user };
    public static AuthResult Fail(string error) => new() { Succeeded = false, Error = error };
}
