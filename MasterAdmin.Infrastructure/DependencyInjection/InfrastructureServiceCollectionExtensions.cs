using FluentValidation;
using MasterAdmin.Application.DTOs;
using MasterAdmin.Application.Ports;
using MasterAdmin.Application.UseCases.Auth;
using MasterAdmin.Application.UseCases.Users;
using MasterAdmin.Application.Validators;
using MasterAdmin.Infrastructure.External.Factories;
using MasterAdmin.Infrastructure.Persistence;
using MasterAdmin.Infrastructure.Persistence.Repositories;
using MasterAdmin.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace MasterAdmin.Infrastructure.DependencyInjection
{
    public static class InfrastructureServiceCollectionExtensions
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            // DbContext
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(
                    configuration.GetConnectionString("DefaultConnection"),
                    b => b.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName)
                )
            );

            // Repositories
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<ITenantRepository, TenantRepository>();
            services.AddScoped<IAuditLogRepository, AuditLogRepository>();

            // Services
            services.AddScoped<IPasswordHasher, PasswordHasher>();
            services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();

            // Use Cases (Handlers)
            services.AddScoped<CreateUserCommandHandler>();
            services.AddScoped<LoginUserQueryHandler>();
            services.AddScoped<GetTenantsByTypeQueryHandler>();

            // Factories
            services.AddScoped<IErpContextFactory, ErpContextFactory>();

            // Validators
            services.AddScoped<IValidator<CreateUserRequest>, CreateUserRequestValidator>();

            return services;
        }
    }
}