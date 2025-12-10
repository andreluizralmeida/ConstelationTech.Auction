using Auction.Domain.Entities.Vehicles;

namespace Auction.Domain.Interfaces;

public interface IVehicleService
{
    Task<Vehicle?> GetById(Guid vehicleId);
}
