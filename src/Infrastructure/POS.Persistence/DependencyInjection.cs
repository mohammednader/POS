using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using POS.Domain.Interfaces.Repositories;
using POS.Domain.Interfaces.Services;
using POS.Persistence.Interceptors;
using POS.Persistence.Repositories;
using POS.Persistence.Seed;
using POS.Persistence.Services;

namespace POS.Persistence;

public static class DependencyInjection
{
    public static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<AuditInterceptor>();
        services.TryAddSingletonOrScopedCurrentUser();

        services.AddDbContext<ApplicationDbContext>((sp, options) =>
        {
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection"),
                b => b.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName));
            options.AddInterceptors(sp.GetRequiredService<AuditInterceptor>());
        });

        services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IRoleRepository, RoleRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<DatabaseSeeder>();
        return services;
    }

    private static void TryAddSingletonOrScopedCurrentUser(this IServiceCollection services)
    {
        // Register a no-op default if the host hasn't registered one (e.g. WPF).
        // ASP.NET Core will replace this with an HttpContext-backed implementation in WebAPI startup.
        if (!services.Any(d => d.ServiceType == typeof(ICurrentUserService)))
            services.AddScoped<ICurrentUserService, NullCurrentUserService>();
    }
}
