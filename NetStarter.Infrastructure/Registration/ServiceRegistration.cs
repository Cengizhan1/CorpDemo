using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NetStarter.Application.Interfaces;
using NetStarter.Domain.Interfaces;
using NetStarter.Infrastructure.Context;
using NetStarter.Infrastructure.Identity;
using NetStarter.Infrastructure.Repositories;
using NetStarter.Application.Settings;
using NetStarter.Infrastructure.Services;

namespace NetStarter.Infrastructure.Registration;

public static class ServiceRegistration
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        var provider = configuration["DatabaseSettings:Provider"]?.ToLowerInvariant();
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        services.AddDbContext<AppDbContext>(options =>
        {
            switch (provider)
            {
                case "sqlserver":
                    options.UseSqlServer(connectionString);
                    break;
                case "postgresql":
                default:
                    options.UseNpgsql(connectionString);
                    break;
            }
        });

        services.AddIdentity<AppUser, IdentityRole>(options =>
        {
            options.Password.RequireDigit = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireUppercase = true;
            options.Password.RequireNonAlphanumeric = false;
            options.Password.RequiredLength = 6;
            options.User.RequireUniqueEmail = true;
        })
        .AddEntityFrameworkStores<AppDbContext>()
        .AddDefaultTokenProviders();

        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IAuthService, AuthService>();

        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped(typeof(IRepository<,>), typeof(Repository<,>));

        services.Configure<FileStorageSettings>(
            configuration.GetSection(FileStorageSettings.SectionName));

        var storageProvider = configuration["FileStorageSettings:Provider"]?.ToLowerInvariant();
        switch (storageProvider)
        {
            case "local":
                services.AddScoped<IFileStorageService, LocalFileStorageService>();
                break;
            case "cloudflare":
            default:
                services.AddScoped<IFileStorageService, CloudflareR2StorageService>();
                break;
        }

        var cacheConnectionString = configuration["CacheSettings:ConnectionString"];
        if (!string.IsNullOrEmpty(cacheConnectionString))
        {
            services.Configure<CacheSettings>(
                configuration.GetSection(CacheSettings.SectionName));
            services.AddSingleton<StackExchange.Redis.IConnectionMultiplexer>(sp =>
                StackExchange.Redis.ConnectionMultiplexer.Connect(cacheConnectionString));
            services.AddScoped<ICacheService, RedisCacheService>();

            services.AddHealthChecks()
                .AddDbContextCheck<AppDbContext>("database")
                .AddRedis(cacheConnectionString, name: "redis");
        }
        else
        {
            services.AddHealthChecks()
                .AddDbContextCheck<AppDbContext>("database");
        }

        return services;
    }
}
