using System.Text.RegularExpressions;

namespace BallastTest.Domain.Ballast;

public sealed record EmailAddress
{
    private static readonly Regex EmailRegex = new(
        @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    public string Value { get; }

    public EmailAddress(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);
        if (!EmailRegex.IsMatch(value))
            throw new ArgumentException("Invalid email address format.", nameof(value));

        Value = value.ToLowerInvariant();
    }

    public override string ToString() => Value;
}
