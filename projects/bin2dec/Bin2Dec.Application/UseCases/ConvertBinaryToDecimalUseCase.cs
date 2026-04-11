using bin2dec.DTOs;
using Bin2dec.Models;

namespace Bin2Dec.Application.UseCases;

public class ConvertBinaryToDecimalUseCase : IConvertBinaryToDecimalUseCase
{
    public double Handle(ConvertBinaryToDecimalRequest bin2Dec)
    {
        var binary = new Binary(bin2Dec.Value);
        
        double result = 0;
        var j = 0;
        for (var i = binary.Value.Length - 1; i >= 0 ; i--)
        {
            var digit = int.Parse(binary.Value[i].ToString()) * Math.Pow(2, j);
            j++;
            result += digit;
        }

        return result;
    }
}