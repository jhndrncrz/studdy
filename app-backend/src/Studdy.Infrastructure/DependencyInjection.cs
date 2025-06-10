using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Studdy.Application.Common.Interfaces;
using Studdy.Infrastructure.Data;
using Studdy.Infrastructure.Services;
using Studdy.Infrastructure.Services.Auth;
using Studdy.Infrastructure.Utilities.Auth;

namespace Studdy.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // Database
        services.AddDbContext<StuddyDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<IStuddyDbContext>(provider => provider.GetRequiredService<StuddyDbContext>());        // Services
        services.AddScoped<IPasswordHasher, PasswordHasher>();
        services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();
        services.AddScoped<ICurrentUserService, CurrentUserService>();

        return services;
    }
}
