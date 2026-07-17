using MasterAdmin.Application.Ports;
using MasterAdmin.Infrastructure.External.Contexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace MasterAdmin.Infrastructure.External.Factories
{
    public class ErpContextFactory : IErpContextFactory
    {
        private readonly ITenantRepository _tenantRepository;
        private readonly ILogger<ErpContextFactory> _logger;

        private const int TIMEOUT_SECONDS = 30; // Optional timeout value

        public ErpContextFactory(ITenantRepository tenantRepository, ILogger<ErpContextFactory> logger)
        {
            _tenantRepository = tenantRepository;
            _logger = logger;
        }

        public async Task<DbContext> CreateContextAsync(int tenantId, CancellationToken cancellationToken = default)
        {
            var tenant = await _tenantRepository.GetByIdAsync(tenantId, cancellationToken) ?? 
                throw new ArgumentException($"Tenant with ID {tenantId} not found.");
            
            if (!tenant.IsActive)
                throw new InvalidOperationException($"Tenant '{tenant.Name}' is inactive.");

            var connectionString = tenant.BuildConnectionString();
            DbContextOptions options = tenant.Type.ToUpper() switch
            {
                "ADM" => CreateOptions<AdmDbContext>(connectionString),
                "CON" => CreateOptions<ConDbContext>(connectionString),
                "NOM" => CreateOptions<NomDbContext>(connectionString),
                _ => throw new NotSupportedException($"Tenant type '{tenant.Type}' is not supported.")
            };

            var contextType = tenant.Type.ToUpper() switch
            {
                "ADM" => typeof(AdmDbContext),
                "CON" => typeof(ConDbContext),
                "NOM" => typeof(NomDbContext),
                _ => throw new NotSupportedException($"Tenant type '{tenant.Type}' is not supported.")
            };

            var context = Activator.CreateInstance(contextType, options) as DbContext ?? 
                throw new InvalidOperationException("Cannot create DbContext instance.");

            _logger.LogInformation("Creating DbContext for tenant {TenantId} ({Type})", tenant.Id, tenant.Type);
            return context;
        }

        private DbContextOptions<T> CreateOptions<T>(string connectionString) where T : DbContext
        {
            var optionsBuilder = new DbContextOptionsBuilder<T>();
            optionsBuilder.UseSqlServer(connectionString, sqlOptions =>
            {
                sqlOptions.CommandTimeout(TIMEOUT_SECONDS);
            });
            
            return optionsBuilder.Options;
        }
    }
}