namespace OrderManagement.Application.Common.Exceptions;

public sealed class ApplicationValidationException : Exception
{
    public ApplicationValidationException(IDictionary<string, string[]> errors)
        : base("Validation failed") => Errors = errors;

    public IDictionary<string, string[]> Errors { get; }
}
