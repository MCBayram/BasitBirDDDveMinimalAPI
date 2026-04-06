using EfCoreExample.Application;
using EfCoreExample.Application.Shipments.Complete;
using EfCoreExample.Application.Shipments.Create;
using EfCoreExample.Application.Shipments.Get;
using EfCoreExample.Application.Shipments.Update;
using EfCoreExample.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using static EfCoreExample.Domain.Shipments.Shipment;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();



app.MapPost("/shipments/{id:guid}/complete", async (
        [FromRoute] Guid id,
        [FromServices] ICompleteShipmentApplicationService completeShipmentApplicationService) =>
    {
        await completeShipmentApplicationService.CompleteAsync(id);

        return Results.Ok();
    })
    .WithName("CompleteShipment");

app.MapGet("/shipments/{id:guid}", async (
    Guid id,
    [FromServices] IGetShipmentApplicationService service) =>
{
    var response = await service.GetByIdAsync(id);
    return response is null ? Results.NotFound() : Results.Ok(response);
});

app.MapPut("/shipments/upgrade", async (
    [FromBody] UpdateShipmentRequestInput input,
    [FromServices] IUpdateShipmentApplicationService service) =>
{
    await service.ExecuteAsync(input);
    return Results.NoContent();
});


app.Run();

public sealed record CreateShipmentRequestBody
{
    public DateTime Eta { get; init; }
}
