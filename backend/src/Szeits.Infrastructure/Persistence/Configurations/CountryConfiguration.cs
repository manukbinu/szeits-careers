using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Szeits.Domain.Entities;

namespace Szeits.Infrastructure.Persistence.Configurations;

public class CountryConfiguration : IEntityTypeConfiguration<Country>
{
    public void Configure(EntityTypeBuilder<Country> builder)
    {
        builder.ToTable("Countries");
        builder.Property(c => c.Name).HasMaxLength(100).IsRequired();
        builder.Property(c => c.Iso2Code).HasMaxLength(2).IsRequired();
        builder.Property(c => c.Iso3Code).HasMaxLength(3).IsRequired();
        builder.Property(c => c.PhoneCode).HasMaxLength(10);
        builder.HasIndex(c => c.Iso2Code).IsUnique();
    }
}
