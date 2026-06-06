namespace OrderManagement.Api.Contracts;

public sealed record LoginResponse(string AccessToken, string TokenType, int ExpiresInMinutes);
