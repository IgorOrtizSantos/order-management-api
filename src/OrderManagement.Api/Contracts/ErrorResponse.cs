namespace OrderManagement.Api.Contracts;

public sealed record ErrorResponse(string Message, object Errors);
