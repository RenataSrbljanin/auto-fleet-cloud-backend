using AFC_backend.Domain.VehicleAggregate;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AFC_backend.Infrastructure.Persistence.Configurations;

public class VehicleConfiguration : IEntityTypeConfiguration<Vehicle>
{
    public void Configure(EntityTypeBuilder<Vehicle> builder)
    {
        builder.HasKey(v => v.Id);

        builder.OwnsOne(v => v.LicensePlate, lp =>
        {
            lp.Property(p => p.Value)
              .HasColumnName("LicensePlate")
              .HasMaxLength(20);
        });

        builder.Property(v => v.Model)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(v => v.FuelType)
            .IsRequired();

        builder.Property(v => v.Status)
            .IsRequired();

        builder.Property(v => v.CreatedAt)
            .IsRequired();

    }
}