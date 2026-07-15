using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Szeits.Domain.Entities;

namespace Szeits.Infrastructure.Persistence.Configurations;

public class VacancyRequiredSkillConfiguration : IEntityTypeConfiguration<VacancyRequiredSkill>
{
    public void Configure(EntityTypeBuilder<VacancyRequiredSkill> builder)
    {
        builder.ToTable("VacancyRequiredSkills");
        builder.HasIndex(v => new { v.VacancyId, v.SkillId }).IsUnique();

        builder.HasOne(v => v.Vacancy)
            .WithMany(v => v.RequiredSkills)
            .HasForeignKey(v => v.VacancyId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(v => v.Skill)
            .WithMany(s => s.VacancyRequiredSkills)
            .HasForeignKey(v => v.SkillId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
