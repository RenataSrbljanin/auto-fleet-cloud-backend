using AFC_backend.Domain.Common;

namespace AFC_backend.Domain.VehicleAggregate;

public sealed class VehicleId : ValueObject
{
    public Guid Value { get; }

    private VehicleId() { } // EF Core

    private VehicleId(Guid value)
    {
        if (value == Guid.Empty)
            throw new ArgumentException("VehicleId cannot be empty");

        Value = value;
    }

    public static VehicleId CreateUnique()
        => new VehicleId(Guid.NewGuid());

    public static VehicleId FromGuid(Guid value)
        => new VehicleId(value);

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value.ToString();
}