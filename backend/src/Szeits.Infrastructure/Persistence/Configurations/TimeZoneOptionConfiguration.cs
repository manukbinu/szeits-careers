using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Szeits.Domain.Entities;

namespace Szeits.Infrastructure.Persistence.Configurations;

public class TimeZoneOptionConfiguration : IEntityTypeConfiguration<TimeZoneOption>
{
    public void Configure(EntityTypeBuilder<TimeZoneOption> builder)
    {
        builder.ToTable("TimeZones");
        builder.Property(t => t.IanaId).HasMaxLength(100).IsRequired();
        builder.Property(t => t.DisplayName).HasMaxLength(150).IsRequired();
        builder.HasIndex(t => t.IanaId).IsUnique();
    }
}
