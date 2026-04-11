using api.Endpoints;
using Bin2Dec.Application.UseCases;
using bin2dec.DTOs;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddScoped<ConvertBinaryToDecimalUseCase>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapGroup("bin2dec").MapApiEndpoints();

app.MapGet("/health", () => Results.Ok("Ok"));

app.Run();