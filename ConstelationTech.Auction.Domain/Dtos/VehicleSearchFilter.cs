namespace Auction.Domain.Dtos;

public class VehicleSearchFilter
{
    public string? Brand { get; set; }
    public string? Model { get; set; }
    public int? Year { get; set; }

    // SUV
    public double? MinLoadCapacity { get; set; }

    // Truck
    public bool? AllWheelDrive { get; set; }

    // Sedan
    public int TrunkCapacityLiters { get; set; }
}