namespace Bin2dec.Exceptions;

public class Bin2DecBaseInputException(string message) : Bin2DecException(DefaultMessagePrefix + message)
{
    private const string DefaultMessagePrefix = "Invalid Input: ";
}