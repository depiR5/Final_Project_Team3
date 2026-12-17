namespace Demo_BLL.DTOs;

/// <summary>
/// Outcome of a business operation. Errors are keyed by request property name; the empty key ("")
/// is used for errors that are not tied to one field.
/// </summary>
public class OperationResult
{
    public const string GeneralKey = "";

    public IReadOnlyDictionary<string, string> Errors { get; private init; } =
        new Dictionary<string, string>();

    public bool Succeeded => Errors.Count == 0;

    public static OperationResult Ok() => new();

    public static OperationResult Fail(string key, string message) =>
        new() { Errors = new Dictionary<string, string> { [key] = message } };

    public static OperationResult Fail(IDictionary<string, string> errors) =>
        new() { Errors = new Dictionary<string, string>(errors) };
}
