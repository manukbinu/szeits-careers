using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Szeits.Application.Common.Interfaces;
using Szeits.Infrastructure.BackgroundJobs;
using Szeits.Infrastructure.Email;
using Szeits.Infrastructure.Files;
using Szeits.Infrastructure.Identity;
using Szeits.Infrastructure.Persistence;
using Szeits.Infrastructure.Persistence.Interceptors;
using Szeits.Infrastructure.Persistence.Repositories;
using Szeits.Infrastructure.Persistence.Seed;
using Szeits.Infrastructure.Reporting;
using Szeits.Infrastructure.ResumeParsing;

namespace Szeits.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddHttpContextAccessor();

        services.AddSingleton(TimeProvider.System);
        services.AddScoped<AuditableEntitySaveChangesInterceptor>();

        var connectionString = configuration.GetConnectionString("DefaultConnection");
        services.AddDbContext<SzeitsDbContext>((sp, options) =>
        {
            options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
            options.AddInterceptors(sp.GetRequiredService<AuditableEntitySaveChangesInterceptor>());
        });

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddScoped<IPasswordHasher, PasswordHasherService>();

        services.Configure<JwtSettings>(configuration.GetSection(JwtSettings.SectionName));
        services.AddScoped<IJwtTokenService, JwtTokenService>();

        services.Configure<SmtpSettings>(configuration.GetSection(SmtpSettings.SectionName));
        services.Configure<AppUrlSettings>(configuration.GetSection(AppUrlSettings.SectionName));
        services.AddScoped<IEmailService, MailKitEmailService>();

        services.Configure<FileStorageSettings>(configuration.GetSection(FileStorageSettings.SectionName));
        services.AddScoped<IFileStorageService, LocalDiskFileStorageService>();

        services.Configure<AnthropicSettings>(configuration.GetSection(AnthropicSettings.SectionName));
        services.AddScoped<IResumeParser, AnthropicResumeParser>();

        // PDFsharp's cross-platform core package does no OS font enumeration on its own and
        // throws without an explicit resolver — see SystemFontResolver's doc comment.
        PdfSharp.Fonts.GlobalFontSettings.FontResolver = new SystemFontResolver();

        services.AddScoped<IPdfExportService, PdfExportService>();
        services.AddScoped<IExcelExportService, ExcelExportService>();
        services.AddScoped<ICsvExportService, CsvExportService>();

        services.AddScoped<DbInitializer>();

        services.Configure<DeadlineReminderSettings>(configuration.GetSection(DeadlineReminderSettings.SectionName));
        services.AddHostedService<DeadlineReminderService>();

        return services;
    }
}
