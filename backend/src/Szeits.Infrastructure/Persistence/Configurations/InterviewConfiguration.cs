using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Szeits.Domain.Entities;

namespace Szeits.Infrastructure.Persistence.Configurations;

public class InterviewConfiguration : IEntityTypeConfiguration<Interview>
{
    public void Configure(EntityTypeBuilder<Interview> builder)
    {
        builder.ToTable("Interviews");

        builder.HasOne(i => i.CandidateTimeZone)
            .WithMany()
            .HasForeignKey(i => i.CandidateTimeZoneId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(i => i.PrimaryInterviewerEmployee)
            .WithMany()
            .HasForeignKey(i => i.PrimaryInterviewerEmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(i => i.Panelists)
            .WithOne(p => p.Interview)
            .HasForeignKey(p => p.InterviewId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
