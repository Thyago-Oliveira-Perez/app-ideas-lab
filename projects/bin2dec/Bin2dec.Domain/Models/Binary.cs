using Bin2dec.Exceptions;

namespace Bin2dec.Models;

public class Binary
{
    public string Value { get; }

    public Binary(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new Bin2DecException("Input cannot be null or empty");

        if (value.Length <= 0)
            throw new Bin2DecBaseInvalidLengthException("Input must have at least 1 digit");

        if (value.Any(c => c != '0' && c != '1'))
            throw new Bin2DecException("Input must be contain only 0 and 1 digit");

        Value = value;
    }

    public override string ToString() => Value;
}