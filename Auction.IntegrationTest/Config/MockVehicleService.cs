using Auction.Domain.Entities.Vehicles;
using Auction.Domain.Interfaces;

namespace Auction.IntegrationTest.Config;

public class MockVehicleService : IVehicleService
{
    private static readonly Dictionary<Guid, Vehicle> _vehicles = new();

    public Task<Vehicle?> GetById(Guid vehicleId)
    {
        if (_vehicles.TryGetValue(vehicleId, out var vehicle))
        {
            return Task.FromResult<Vehicle?>(vehicle);
        }

        return Task.FromResult<Vehicle?>(null);
    }

    public void AddVehicle(Vehicle vehicle)
    {
        _vehicles[vehicle.Id] = vehicle;
    }

    public void Clear()
    {
        _vehicles.Clear();
    }
}
