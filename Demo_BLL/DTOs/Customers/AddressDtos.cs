namespace Demo_BLL.DTOs.Customers;

public sealed record AddressDto(Guid Id, string? Label, string City, string? Area, string AddressLine, bool IsDefault);

public sealed record SaveAddressRequest(string? Label, string City, string? Area, string AddressLine, bool IsDefault);
