using bin2dec.Exceptions;

namespace bin2dec.Models;

public class Bin2DecValue
{
    public string Value { get; }

    public Bin2DecValue(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new Bin2DecException("Input cannot be null or empty");

        if (value.Length > 8)
            throw new Bin2DecBaseInvalidLengthException("Input must have maximum 8 digits");

        if (value.Any(c => c != '0' && c != '1'))
            throw new Bin2DecException("Input must be a binary number");

        Value = value;
    }

    public override string ToString() => Value;
}