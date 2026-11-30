using JoyGames.Core.Interfaces.Repositories;
using JoyGames.Core.Interfaces.Services;
using JoyGames.Infrastructure.Data;
using JoyGames.Infrastructure.Data.Interfaces;
using JoyGames.Infrastructure.Data.Repositories;
using JoyGames.Infrastructure.Options;
using JoyGames.Infrastructure.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace JoyGames.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<SmtpOptions>(configuration.GetSection(SmtpOptions.SectionName));

        services.AddSingleton<IDbConnectionFactory, DbConnectionFactory>();

        services.AddScoped<IGameRepository, GameRepository>();

        services.AddScoped<IPasswordHasher, BcryptPasswordHasher>();
        services.AddScoped<IEmailService, EmailService>();

        return services;
    }
}