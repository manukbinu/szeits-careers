using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Szeits.Application.Common.Interfaces;
using Szeits.Domain.Constants;
using Szeits.Domain.Entities;

namespace Szeits.Infrastructure.Persistence.Seed;

/// <summary>Idempotent startup seeder — every step checks for existing data first, so it is
/// safe to run on every application start. Seeds: Roles (5 fixed), Permissions (reflected from
/// PermissionCodes), RolePermissions (from RolePermissionMatrix), Countries, TimeZones, and
/// exactly one bootstrap SuperAdmin (only created if zero SuperAdmin users exist — nothing in
/// the UI can create a SuperAdmin, so this is the only provisioning path).</summary>
public class DbInitializer(
    SzeitsDbContext context,
    IPasswordHasher passwordHasher,
    IConfiguration configuration,
    ILogger<DbInitializer> logger)
{
    public async Task RunAsync(CancellationToken cancellationToken = default)
    {
        await SeedRolesAsync(cancellationToken);
        await SeedPermissionsAsync(cancellationToken);
        await SeedRolePermissionsAsync(cancellationToken);
        await SeedCountriesAsync(cancellationToken);
        await SeedTimeZonesAsync(cancellationToken);
        await SeedBootstrapSuperAdminAsync(cancellationToken);
        await SeedDepartmentsAsync(cancellationToken);
        await SeedSkillsAsync(cancellationToken);
    }

    private async Task SeedRolesAsync(CancellationToken cancellationToken)
    {
        if (await context.Roles.IgnoreQueryFilters().AnyAsync(cancellationToken)) return;

        var roles = RoleNames.All.Select((name, index) => new Role
        {
            Id = index + 1,
            Name = name,
            CreatedAt = DateTime.UtcNow,
        });

        context.Roles.AddRange(roles);
        await context.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Seeded {Count} roles", RoleNames.All.Count);
    }

    /// <summary>Diffs against PermissionCodes rather than early-returning once any row exists, so
    /// permission codes added after go-live reach an already-seeded database on the next
    /// startup instead of being silently skipped forever.</summary>
    private async Task SeedPermissionsAsync(CancellationToken cancellationToken)
    {
        var codes = typeof(PermissionCodes)
            .GetFields(BindingFlags.Public | BindingFlags.Static)
            .Where(f => f.FieldType == typeof(string))
            .Select(f => (string)f.GetValue(null)!)
            .ToList();

        var existingCodes = await context.Permissions.IgnoreQueryFilters().Select(p => p.Code).ToListAsync(cancellationToken);
        var missingCodes = codes.Except(existingCodes).ToList();
        if (missingCodes.Count == 0) return;

        var permissions = missingCodes.Select(code => new Permission
        {
            Code = code,
            Module = code.Contains('.') ? code[..code.IndexOf('.')] : code,
            CreatedAt = DateTime.UtcNow,
        });

        context.Permissions.AddRange(permissions);
        await context.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Seeded {Count} permissions", missingCodes.Count);
    }

    /// <summary>Diffs against RolePermissionMatrix rather than early-returning once any row
    /// exists, so grants for newly added permission codes reach an already-seeded database on
    /// the next startup instead of being silently skipped forever.</summary>
    private async Task SeedRolePermissionsAsync(CancellationToken cancellationToken)
    {
        var roles = await context.Roles.IgnoreQueryFilters().ToDictionaryAsync(r => r.Name, cancellationToken);
        var permissions = await context.Permissions.IgnoreQueryFilters().ToDictionaryAsync(p => p.Code, cancellationToken);
        var existingGrants = await context.RolePermissions.IgnoreQueryFilters()
            .Select(rp => new { rp.RoleId, rp.PermissionId })
            .ToHashSetAsync(cancellationToken);

        var rolePermissions = new List<RolePermission>();
        foreach (var (roleName, permissionCodes) in RolePermissionMatrix.ByRole)
        {
            if (!roles.TryGetValue(roleName, out var role)) continue;

            foreach (var code in permissionCodes)
            {
                if (!permissions.TryGetValue(code, out var permission)) continue;
                if (existingGrants.Contains(new { RoleId = role.Id, PermissionId = permission.Id })) continue;

                rolePermissions.Add(new RolePermission
                {
                    RoleId = role.Id,
                    PermissionId = permission.Id,
                    CreatedAt = DateTime.UtcNow,
                });
            }
        }

        if (rolePermissions.Count == 0) return;

        context.RolePermissions.AddRange(rolePermissions);
        await context.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Seeded {Count} role-permission grants", rolePermissions.Count);
    }

    private async Task SeedCountriesAsync(CancellationToken cancellationToken)
    {
        if (await context.Countries.IgnoreQueryFilters().AnyAsync(cancellationToken)) return;

        var countries = CountrySeedData.Countries.Select(c => new Country
        {
            Name = c.Name,
            Iso2Code = c.Iso2,
            Iso3Code = c.Iso3,
            PhoneCode = c.PhoneCode,
            CreatedAt = DateTime.UtcNow,
        });

        context.Countries.AddRange(countries);
        await context.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Seeded {Count} countries", CountrySeedData.Countries.Length);
    }

    private async Task SeedTimeZonesAsync(CancellationToken cancellationToken)
    {
        if (await context.TimeZones.IgnoreQueryFilters().AnyAsync(cancellationToken)) return;

        // TimeZoneInfo.GetSystemTimeZones() returns Windows-style ids ("Pacific Standard Time")
        // on Windows but genuine IANA ids ("America/Los_Angeles") on Linux — normalize to IANA
        // everywhere so dev (Windows) and prod (Linux) seed identical, DST-safe data.
        var zones = new List<TimeZoneOption>();
        var seenIanaIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var tz in TimeZoneInfo.GetSystemTimeZones())
        {
            var ianaId = tz.HasIanaId
                ? tz.Id
                : TimeZoneInfo.TryConvertWindowsIdToIanaId(tz.Id, out var converted) ? converted : null;

            if (ianaId is null || !seenIanaIds.Add(ianaId)) continue;

            zones.Add(new TimeZoneOption
            {
                IanaId = ianaId,
                DisplayName = tz.DisplayName,
                UtcOffsetMinutes = (int)tz.BaseUtcOffset.TotalMinutes,
                CreatedAt = DateTime.UtcNow,
            });
        }

        context.TimeZones.AddRange(zones);
        await context.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Seeded {Count} time zones", zones.Count);
    }

    private async Task SeedBootstrapSuperAdminAsync(CancellationToken cancellationToken)
    {
        var superAdminRole = await context.Roles.IgnoreQueryFilters()
            .FirstOrDefaultAsync(r => r.Name == RoleNames.SuperAdmin, cancellationToken);
        if (superAdminRole is null) return;

        var hasSuperAdmin = await context.UserRoles.IgnoreQueryFilters()
            .AnyAsync(ur => ur.RoleId == superAdminRole.Id, cancellationToken);
        if (hasSuperAdmin) return;

        var email = configuration["InitialSuperAdmin:Email"];
        var password = configuration["InitialSuperAdmin:Password"];
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            logger.LogWarning(
                "No SuperAdmin exists and InitialSuperAdmin:Email/:Password are not configured " +
                "(set via 'dotnet user-secrets' in dev). Skipping bootstrap SuperAdmin seed.");
            return;
        }

        var user = new User
        {
            Email = email,
            PasswordHash = passwordHasher.Hash(password),
            FirstName = "Super",
            LastName = "Admin",
            IsEmailVerified = true,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
        };

        context.Users.Add(user);
        await context.SaveChangesAsync(cancellationToken);

        context.UserRoles.Add(new UserRole
        {
            UserId = user.Id,
            RoleId = superAdminRole.Id,
            CreatedAt = DateTime.UtcNow,
        });
        await context.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Seeded bootstrap SuperAdmin account for {Email}", email);
    }

    private async Task SeedDepartmentsAsync(CancellationToken cancellationToken)
    {
        if (await context.Departments.IgnoreQueryFilters().AnyAsync(cancellationToken)) return;

        string[] names = ["Engineering", "Sales", "Marketing", "Human Resources", "Finance", "Operations"];

        var departments = names.Select(name => new Department
        {
            Name = name,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
        });

        context.Departments.AddRange(departments);
        await context.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Seeded {Count} starter departments", names.Length);
    }

    private async Task SeedSkillsAsync(CancellationToken cancellationToken)
    {
        if (await context.Skills.IgnoreQueryFilters().AnyAsync(cancellationToken)) return;

        var technical = new[]
        {
            "C#", ".NET", "JavaScript", "TypeScript", "Angular", "React", "SQL", "MySQL",
            "Python", "Java", "AWS", "Azure", "Docker", "Kubernetes", "Git", "REST APIs",
        };
        var soft = new[]
        {
            "Communication", "Leadership", "Teamwork", "Problem Solving", "Time Management",
            "Adaptability", "Critical Thinking", "Project Management",
        };

        var skills = technical.Select(name => new Skill { Name = name, Category = "Technical", CreatedAt = DateTime.UtcNow })
            .Concat(soft.Select(name => new Skill { Name = name, Category = "Soft Skill", CreatedAt = DateTime.UtcNow }));

        context.Skills.AddRange(skills);
        await context.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Seeded {Count} starter skills", technical.Length + soft.Length);
    }
}
