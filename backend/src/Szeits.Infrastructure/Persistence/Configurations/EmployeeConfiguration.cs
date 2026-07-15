using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Szeits.Domain.Entities;

namespace Szeits.Infrastructure.Persistence.Configurations;

public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
{
    public void Configure(EntityTypeBuilder<Employee> builder)
    {
        builder.ToTable("Employees");
        builder.Property(e => e.EmployeeCode).HasMaxLength(30).IsRequired();
        builder.HasIndex(e => e.EmployeeCode).IsUnique();
        builder.Property(e => e.JobTitle).HasMaxLength(150).IsRequired();
        builder.Property(e => e.BaseSalary).HasPrecision(18, 2);

        builder.HasIndex(e => e.CandidateId).IsUnique();
        builder.HasOne(e => e.Candidate)
            .WithOne(c => c.Employee)
            .HasForeignKey<Employee>(e => e.CandidateId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.Department)
            .WithMany(d => d.Employees)
            .HasForeignKey(e => e.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.Manager)
            .WithMany(e => e.DirectReports)
            .HasForeignKey(e => e.ManagerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.Country)
            .WithMany()
            .HasForeignKey(e => e.CountryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.TimeZone)
            .WithMany()
            .HasForeignKey(e => e.TimeZoneId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
