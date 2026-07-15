using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Szeits.Domain.Entities;

namespace Szeits.Infrastructure.Persistence.Configurations;

public class EducationConfiguration : IEntityTypeConfiguration<Education>
{
    public void Configure(EntityTypeBuilder<Education> builder)
    {
        builder.ToTable("Education");
        builder.Property(e => e.InstitutionName).HasMaxLength(200).IsRequired();
        builder.Property(e => e.Degree).HasMaxLength(150).IsRequired();
        builder.Property(e => e.FieldOfStudy).HasMaxLength(150).IsRequired();
    }
}
