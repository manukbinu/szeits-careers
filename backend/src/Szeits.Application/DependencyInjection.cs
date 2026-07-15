using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Szeits.Application.Features.Accounts;
using Szeits.Application.Features.Auth;

namespace Szeits.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);

        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IAccountService, AccountService>();

        return services;
    }
}
