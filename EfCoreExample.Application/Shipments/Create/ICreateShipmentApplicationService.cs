namespace EfCoreExample.Application.Shipments.Create;

public interface ICreateShipmentApplicationService
{
    Task<Guid> CreateAsync(CreateShipmentRequestInput input);
}
public sealed record CreateShipmentRequestInput
{
    public DateTime Eta { get; init; }
}