using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Szeits.Domain.Entities;

namespace Szeits.Infrastructure.Persistence.Configurations;

public class CandidateConfiguration : IEntityTypeConfiguration<Candidate>
{
    public void Configure(EntityTypeBuilder<Candidate> builder)
    {
        builder.ToTable("Candidates");

        builder.Property(c => c.ResumeRawText).HasColumnType("longtext");
        builder.Property(c => c.CurrentSalary).HasPrecision(18, 2);
        builder.Property(c => c.ExpectedSalary).HasPrecision(18, 2);
        builder.Property(c => c.YearsOfExperience).HasPrecision(5, 2);

        builder.HasIndex(c => c.UserId).IsUnique();
        builder.HasOne(c => c.User)
            .WithOne(u => u.Candidate)
            .HasForeignKey<Candidate>(c => c.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(c => c.Country)
            .WithMany()
            .HasForeignKey(c => c.CountryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(c => c.NationalityCountry)
            .WithMany()
            .HasForeignKey(c => c.NationalityCountryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(c => c.TimeZone)
            .WithMany()
            .HasForeignKey(c => c.TimeZoneId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(c => c.CandidateSkills).WithOne(cs => cs.Candidate).HasForeignKey(cs => cs.CandidateId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(c => c.Education).WithOne(e => e.Candidate).HasForeignKey(e => e.CandidateId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(c => c.Experience).WithOne(e => e.Candidate).HasForeignKey(e => e.CandidateId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(c => c.Certifications).WithOne(c => c.Candidate).HasForeignKey(c => c.CandidateId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(c => c.Languages).WithOne(l => l.Candidate).HasForeignKey(l => l.CandidateId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(c => c.Projects).WithOne(p => p.Candidate).HasForeignKey(p => p.CandidateId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(c => c.Applications).WithOne(a => a.Candidate).HasForeignKey(a => a.CandidateId).OnDelete(DeleteBehavior.Restrict);
    }
}
