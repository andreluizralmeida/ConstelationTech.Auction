using Auction.Domain.Dtos;
using Auction.Domain.Entities.Vehicles;

public class VehicleService
{    
    private static readonly Dictionary<Guid, Vehicle> Vehicles = new();
    
    public Task<Vehicle> CreateVehicleAsync(CreateVehicleRequest request)
    {
        Vehicle vehicle;
        
        switch (request.Type)
        {
            case "Truck":
                vehicle = new Truck
                {
                    LoadCapacityTons = request.LoadCapacityTons ?? 0
                };
                break;
            case "SUV":
                vehicle = new SUV { 
                    AllWheelDrive = request.AllWheelDrive ?? false,
                    SeatingCapacity = request.SeatingCapacity ?? 5
                };
                break;
            case "Sedan":
            default:
                vehicle = new Sedan
                {
                    TrunkCapacityLiters = request.TrunkCapacityLiters ?? 450
                }; 
                break;
        }
        
        vehicle.Id = Guid.NewGuid();
        vehicle.Make = request.Make;
        vehicle.Model = request.Model;
        vehicle.Year = request.Year;

        Vehicles.Add(vehicle.Id, vehicle);

        Console.WriteLine($"[VehicleService] Created vehicle {vehicle.Id}: {vehicle.Make} {vehicle.Model}");

        return Task.FromResult(vehicle);
    }

    
    public Task<List<Vehicle>> SearchAsync(VehicleSearchFilter searchFilter)
    {
        var results = Vehicles.Values.AsEnumerable();
        
        if (!string.IsNullOrEmpty(searchFilter.Brand))
        {
            results = results.Where(v => v.Make.Contains(searchFilter.Brand, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrEmpty(searchFilter.Model))
        {
            results = results.Where(v => v.Model.Contains(searchFilter.Model, StringComparison.OrdinalIgnoreCase));
        }

        if (searchFilter.Year.HasValue && searchFilter.Year.Value > 0)
        {
            results = results.Where(v => v.Year == searchFilter.Year.Value);
        }

        if (searchFilter.MinLoadCapacity.HasValue)
        {
            results = results
                .OfType<Truck>()
                .Where(t => t.LoadCapacityTons >= searchFilter.MinLoadCapacity.Value)
                .Cast<Vehicle>(); 
        }

        if (searchFilter.AllWheelDrive.HasValue)
        {
            results = results
                .OfType<SUV>()
                .Where(s => s.AllWheelDrive == searchFilter.AllWheelDrive.Value)
                .Cast<Vehicle>();
        }

        return Task.FromResult(results.ToList());
    }

    public async Task<Vehicle?> GetById(Guid vehicleId)
    {
        var results = Vehicles.Values.AsEnumerable();

        var vehicle = results.FirstOrDefault(v => v.Id == vehicleId);

        return await Task.FromResult(vehicle);
    }
}