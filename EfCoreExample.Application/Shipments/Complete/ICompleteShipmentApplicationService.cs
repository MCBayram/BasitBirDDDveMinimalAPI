namespace EfCoreExample.Application.Shipments.Complete;

public interface ICompleteShipmentApplicationService
{
    Task CompleteAsync(Guid shipmentId);
}