using Demo_BLL.DTOs.Auth;

namespace Demo_BLL.DTOs.Customers;

public sealed record CustomerRegisterRequest(string FullName, string Email, string Phone, string Password);

public sealed class CustomerAuthResult
{
    public bool Succeeded { get; private init; }
    public string? Error { get; private init; }
    public AuthenticatedUser? User { get; private init; }

    /// <summary>The Customer row of this account in the current store. Null if it could not be created (e.g. no phone yet).</summary>
    public Guid? CustomerId { get; private init; }

    public static CustomerAuthResult Success(AuthenticatedUser user, Guid? customerId) =>
        new() { Succeeded = true, User = user, CustomerId = customerId };

    public static CustomerAuthResult Fail(string error) => new() { Succeeded = false, Error = error };
}
