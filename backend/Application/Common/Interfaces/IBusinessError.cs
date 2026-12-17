namespace Application.Common.Interfaces;

/// <summary>
/// The interface is used to define the business error
/// </summary>
public interface IBusinessError
{
    bool Success { get; }
    string Code { get; }
    int Status { get; }
    string Message { get; }
    IDictionary<string, string?[]>? Errors => null;
}