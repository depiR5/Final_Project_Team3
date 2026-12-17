namespace Demo_BLL.DTOs.Common;

public sealed class OperationResult
{
    public bool Succeeded { get; private init; }
    public string? Error { get; private init; }

    public static OperationResult Success() => new() { Succeeded = true };
    public static OperationResult Fail(string error) => new() { Succeeded = false, Error = error };
}
