using OrderManagement.Domain.Common.Exceptions;

namespace OrderManagement.Domain.Common.GuardClauses;

public static class Guard
{
    public static void AgainstEmpty(Guid value, string message)
    {
        if (value == Guid.Empty) throw new DomainException(message);
    }

    public static void AgainstNullOrWhiteSpace(string? value, string message)
    {
        if (string.IsNullOrWhiteSpace(value)) throw new DomainException(message);
    }

    public static void AgainstLessOrEqualZero(int value, string message)
    {
        if (value <= 0) throw new DomainException(message);
    }

    public static void AgainstLessOrEqualZero(decimal value, string message)
    {
        if (value <= 0) throw new DomainException(message);
    }
}
