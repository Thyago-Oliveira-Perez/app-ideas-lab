using Bin2Dec.Application.UseCases;
using bin2dec.DTOs;

namespace api.Endpoints;

public static class Bin2DecEndpoints
{
    public static RouteGroupBuilder MapApiEndpoints(this RouteGroupBuilder routeGroupBuilder)
    {
        routeGroupBuilder.MapPost("/convert", ConvertBinaryToDecimal)
            .Accepts<ConvertBinaryToDecimalRequest>("application/json")
            .Produces(200)
            .ProducesProblem(400)
            .ProducesProblem(500);

        return routeGroupBuilder;
    }

    private static double ConvertBinaryToDecimal(ConvertBinaryToDecimalRequest input, ConvertBinaryToDecimalUseCase useCase)
    {
        return useCase.Handle(input);
    }
}