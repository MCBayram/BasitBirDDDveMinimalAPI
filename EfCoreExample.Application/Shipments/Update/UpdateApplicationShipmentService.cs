using EfCoreExample.Domain.Abstractions;
using EfCoreExample.Domain.Shipments;
using System;
using System.Collections.Generic;
using System.Text;
using static EfCoreExample.Domain.Shipments.Shipment;

namespace EfCoreExample.Application.Shipments.Update
{
    internal sealed class UpdateShipmentApplicationService(
    IShipmentRepository shipmentRepository,
    IUnitOfWork unitOfWork) : IUpdateShipmentApplicationService
    {
        public async Task ExecuteAsync(UpdateShipmentRequestInput input)
        {
            var shipment = await shipmentRepository.GetByIdAsync(input.Id);

            if (shipment is null)
                throw new Exception("Kargo bulunamadı.");

            shipment.UpdateEta(input.NewEta);

            await unitOfWork.SaveChangesAsync();
        }
    }
}
