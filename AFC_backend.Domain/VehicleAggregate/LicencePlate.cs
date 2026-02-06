using AFC_backend.Domain.Common;

namespace AFC_backend.Domain.VehicleAggregate;

public class LicensePlate : ValueObject
{
    public string Value { get; }

    private LicensePlate() { }

    public LicensePlate(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("License plate cannot be empty");

        Value = value.ToUpper();
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value;
}