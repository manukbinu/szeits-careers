using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Szeits.Domain.Entities;

namespace Szeits.Infrastructure.Persistence.Configurations;

public class VacancyConfiguration : IEntityTypeConfiguration<Vacancy>
{
    public void Configure(EntityTypeBuilder<Vacancy> builder)
    {
        builder.ToTable("Vacancies");
        builder.Property(v => v.Title).HasMaxLength(200).IsRequired();
        builder.Property(v => v.Slug).HasMaxLength(220).IsRequired();
        builder.HasIndex(v => v.Slug).IsUnique();
        builder.Property(v => v.Description).HasColumnType("longtext").IsRequired();
        builder.Property(v => v.MinSalary).HasPrecision(18, 2);
        builder.Property(v => v.MaxSalary).HasPrecision(18, 2);
        builder.Property(v => v.MinExperienceYears).HasPrecision(5, 2);
        builder.Property(v => v.MaxExperienceYears).HasPrecision(5, 2);

        builder.HasOne(v => v.Department)
            .WithMany(d => d.Vacancies)
            .HasForeignKey(v => v.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(v => v.Country)
            .WithMany()
            .HasForeignKey(v => v.CountryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(v => v.HiringManagerEmployee)
            .WithMany()
            .HasForeignKey(v => v.HiringManagerEmployeeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
