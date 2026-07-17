using MasterAdmin.Application.Ports;
using MasterAdmin.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace MasterAdmin.Infrastructure.Persistence.Repositories
{
    public class TenantRepository : ITenantRepository
    {
        private readonly AppDbContext _context;

        public TenantRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Tenant?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
            => await _context.Tenants.FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

        public async Task<Tenant?> GetByNameAsync(string name, CancellationToken cancellationToken = default)
            => await _context.Tenants.FirstOrDefaultAsync(t => t.Name == name, cancellationToken);

        public async Task<IEnumerable<Tenant>> GetByTypeAsync(string type, CancellationToken cancellationToken = default)
            => await _context.Tenants
                .Where(t => t.Type == type && t.IsActive)
                .ToListAsync(cancellationToken);

        public async Task<IEnumerable<Tenant>> GetAllActiveAsync(CancellationToken cancellationToken = default)
            => await _context.Tenants
                .Where(t => t.IsActive)
                .ToListAsync(cancellationToken);

        public async Task AddAsync(Tenant tenant, CancellationToken cancellationToken = default)
        {
            await _context.Tenants.AddAsync(tenant, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task UpdateAsync(Tenant tenant, CancellationToken cancellationToken = default)
        {
            _context.Tenants.Update(tenant);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken = default)
            => await _context.Tenants.AnyAsync(t => t.Name == name, cancellationToken);
    }
}