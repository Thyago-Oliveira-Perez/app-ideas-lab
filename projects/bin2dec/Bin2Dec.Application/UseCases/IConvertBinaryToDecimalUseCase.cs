using bin2dec.DTOs;

namespace Bin2Dec.Application.UseCases;

public interface IConvertBinaryToDecimalUseCase
{
    double Handle(ConvertBinaryToDecimalRequest input);
}