using AFC_backend.Domain.Common;
using AFC_backend.Domain.Enums;

namespace AFC_backend.Domain.VehicleAggregate;

public class Vehicle : Entity
{
    public LicensePlate LicensePlate { get; private set; } = default!;
    public string Model { get; private set; } = default!;
    public FuelType FuelType { get; private set; } = default!;
    public VehicleStatus Status { get; private set; } = default!;
    public DateTime CreatedAt { get; private set; } = default!;

    private Vehicle() { } // EF Core

    public Vehicle(LicensePlate licensePlate, string model, FuelType fuelType)
    {
        LicensePlate = licensePlate;
        Model = model;
        FuelType = fuelType;
        Status = VehicleStatus.Active;
        CreatedAt = DateTime.UtcNow;
    }

    public void SetStatus(VehicleStatus status)
    {
        Status = status;
    }
}