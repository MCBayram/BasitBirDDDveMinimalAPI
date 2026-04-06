using EfCoreExample.Domain.Abstractions;
using EfCoreExample.Domain.Shipments;

namespace EfCoreExample.Application.Shipments.Create;

internal sealed class CreateShipmentApplicationService(IShipmentRepository shipmentRepository, IUnitOfWork unitOfWork): ICreateShipmentApplicationService
{
    public async Task<Guid> CreateAsync(CreateShipmentRequestInput input)
    {
        var eta = input.Eta;

        var no = Random.Shared.Next(100_000, 999_999).ToString();

        var shipment = new Shipment(eta, no);
        
        await shipmentRepository.AddAsync(shipment);
        
        await unitOfWork.SaveChangesAsync();

        return shipment.Id;
    }
}