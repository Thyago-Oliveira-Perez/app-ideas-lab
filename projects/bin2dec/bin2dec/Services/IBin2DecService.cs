using bin2dec.Models;

namespace bin2dec.Services;

public interface IBin2DecService
{
    double CalculateDecimalValue(Bin2DecValue input);
}