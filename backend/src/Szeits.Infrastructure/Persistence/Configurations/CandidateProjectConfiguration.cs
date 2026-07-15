using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Szeits.Domain.Entities;

namespace Szeits.Infrastructure.Persistence.Configurations;

public class CandidateProjectConfiguration : IEntityTypeConfiguration<CandidateProject>
{
    public void Configure(EntityTypeBuilder<CandidateProject> builder)
    {
        builder.ToTable("CandidateProjects");
        builder.Property(p => p.ProjectName).HasMaxLength(200).IsRequired();
    }
}
