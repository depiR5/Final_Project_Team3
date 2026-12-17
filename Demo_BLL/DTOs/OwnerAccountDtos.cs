namespace Demo_BLL.DTOs;

public record OwnerSignUpRequest(
    string? FullName,
    string? Phone,
    string? Email,
    string? ConfirmEmail,
    string? Password,
    bool AcceptedTerms);

public record OwnerSignInRequest(
    string? Email,
    string? Password);

/// <summary>Minimal identity data the presentation layer needs to issue a sign-in cookie.</summary>
public record AuthenticatedOwner(Guid UserId, string FullName, string Email);

/// <summary>
/// Outcome of a sign-up / sign-in operation. Errors are keyed by request property name
/// ("Email", "Password", ...). The empty key ("") is used for errors that are not tied to one field.
/// </summary>
public class AuthResult
{
    public const string GeneralKey = "";

    public AuthenticatedOwner? Owner { get; private init; }

    public IReadOnlyDictionary<string, string> Errors { get; private init; } =
        new Dictionary<string, string>();

    public bool Succeeded => Owner is not null;

    public static AuthResult Success(AuthenticatedOwner owner) => new() { Owner = owner };

    public static AuthResult Fail(string key, string message) =>
        new() { Errors = new Dictionary<string, string> { [key] = message } };

    public static AuthResult Fail(IDictionary<string, string> errors) =>
        new() { Errors = new Dictionary<string, string>(errors) };
}
