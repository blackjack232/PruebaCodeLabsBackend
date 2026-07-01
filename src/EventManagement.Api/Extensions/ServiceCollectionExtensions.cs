namespace EventManagement.Api.Extensions;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using AutoMapper;
using EventManagement.Application.Services;
using EventManagement.Application.Mappings;
using EventManagement.Infrastructure.Persistence;
using EventManagement.Domain.Interfaces;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        // DbContext
        services.AddDbContext<ApplicationDbContext>(options =>
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
            options.UseSqlServer(connectionString, sqlOptions =>
            {
                sqlOptions.EnableRetryOnFailure(maxRetryCount: 3);
            });
        });

        // Unit of Work
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }

    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        // Service interfaces registration
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IEventService, EventService>();
        services.AddScoped<IRegistrationService, RegistrationService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IUserService, UserService>();

        // AutoMapper - configure profiles
        var config = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<UserProfile>();
            cfg.AddProfile<EventProfile>();
            cfg.AddProfile<RegistrationProfile>();
            cfg.AddProfile<CategoryProfile>();
        });
        services.AddSingleton(config.CreateMapper());

        // FluentValidation
        services.AddFluentValidation();

        return services;
    }

    private static IServiceCollection AddFluentValidation(this IServiceCollection services)
    {
        // Will be configured in next phase
        return services;
    }
}
