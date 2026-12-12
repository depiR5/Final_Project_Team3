namespace Demo_BLL.DTOs.Customers;

public sealed record CustomerProfileDto(Guid UserId, string Email, string FullName, string? Phone, bool HasCustomerInStore);

public sealed record UpdateProfileRequest(string FullName, string Phone);
