using EfCoreExample.Application.Shipments.Complete;
using EfCoreExample.Application.Shipments.Create;
using EfCoreExample.Application.Shipments.Get;
using EfCoreExample.Application.Shipments.Update;
using Microsoft.Extensions.DependencyInjection;

namespace EfCoreExample.Application;

public static class ApplicationExtensions
{
    public static void AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ICreateShipmentApplicationService, CreateShipmentApplicationService>();
        services.AddScoped<ICompleteShipmentApplicationService, CompleteShipmentApplicationService>();
        services.AddScoped<IGetShipmentApplicationService, GetShipmentApplicationService>();
        services.AddScoped<IUpdateShipmentApplicationService, UpdateShipmentApplicationService>();
    }
}