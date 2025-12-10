namespace Auction.Domain.Dtos;

public class CreateVehicleRequest
{
    public string Type { get; set; } = string.Empty;
    public string Make { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int Year { get; set; }

    // Truck
    public double? LoadCapacityTons { get; set; }

    // SUV
    public bool? AllWheelDrive { get; set; }
    public int? SeatingCapacity { get; set; }

    // Sedan
    public int? TrunkCapacityLiters { get; set; }
}