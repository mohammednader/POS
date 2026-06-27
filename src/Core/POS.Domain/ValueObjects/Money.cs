namespace POS.Domain.ValueObjects;
public record Money(decimal Amount, string Currency = "SAR")
{
    public static Money Zero(string currency = "SAR") => new(0, currency);
    public Money Add(Money other) => this with { Amount = Amount + other.Amount };
    public Money Multiply(decimal factor) => this with { Amount = Amount * factor };
}
