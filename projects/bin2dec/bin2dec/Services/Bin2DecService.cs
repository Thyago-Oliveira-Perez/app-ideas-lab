using bin2dec.Models;

namespace bin2dec.Services;

public class Bin2DecService : IBin2DecService
{
    public double CalculateDecimalValue(Bin2DecValue bin2Dec)
    {
        double result = 0;
        var j = 0;
        for (var i = bin2Dec.Value.Length - 1; i >= 0 ; i--)
        {
            var digit = int.Parse(bin2Dec.Value[i].ToString()) * Math.Pow(2, j);
            j++;
            result += digit;
        }

        return result;
    }
}