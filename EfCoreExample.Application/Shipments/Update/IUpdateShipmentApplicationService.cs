using System;
using System.Collections.Generic;
using System.Text;
using static EfCoreExample.Domain.Shipments.Shipment;

namespace EfCoreExample.Application.Shipments.Update
{
    public interface IUpdateShipmentApplicationService
    {
        Task ExecuteAsync(UpdateShipmentRequestInput input);
    }
}
