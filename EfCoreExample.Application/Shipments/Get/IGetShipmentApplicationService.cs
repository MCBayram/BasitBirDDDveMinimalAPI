using System;
using System.Collections.Generic;
using System.Text;

namespace EfCoreExample.Application.Shipments.Get
{
    public interface IGetShipmentApplicationService
    {
        Task<GetShipmentResponse?> GetByIdAsync(Guid id);
    }
}
