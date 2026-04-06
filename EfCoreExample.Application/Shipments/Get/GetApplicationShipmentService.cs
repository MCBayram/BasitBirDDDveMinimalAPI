using EfCoreExample.Domain.Shipments;
using System;
using System.Collections.Generic;
using System.Text;

namespace EfCoreExample.Application.Shipments.Get
{
    internal sealed class GetShipmentApplicationService(IShipmentRepository shipmentRepository)
    : IGetShipmentApplicationService
    {
        public async Task<GetShipmentResponse?> GetByIdAsync(Guid id)
        {
            var shipment = await shipmentRepository.GetByIdAsync(id);

            if (shipment is null) return null;

            return new GetShipmentResponse(
                shipment.Id,
                shipment.No,
                shipment.Status,
                shipment.Eta,
                shipment.Ata,
                shipment.IsDelayed 
            );
        }
    }
    public sealed record GetShipmentResponse(
    Guid Id,
    string No,
    string Status,
    DateTime Eta,
    DateTime? Ata,
    bool IsDelayed);
}
