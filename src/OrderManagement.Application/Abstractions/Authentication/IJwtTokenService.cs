namespace OrderManagement.Application.Abstractions.Authentication;

public interface IJwtTokenService
{
    string GenerateToken(string email);
}
