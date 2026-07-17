using MasterAdmin.Domain.Entities;

namespace MasterAdmin.Application.Ports
{
    public interface ITenantRepository
    {
        Task<Tenant?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        
        Task<Tenant?> GetByNameAsync(string name, CancellationToken cancellationToken = default);
        
        Task<IEnumerable<Tenant>> GetByTypeAsync(string type, CancellationToken cancellationToken = default); // "ADM", "CON", "NOM"
        
        Task<IEnumerable<Tenant>> GetAllActiveAsync(CancellationToken cancellationToken = default);
        
        Task AddAsync(Tenant tenant, CancellationToken cancellationToken = default);
        
        Task UpdateAsync(Tenant tenant, CancellationToken cancellationToken = default);
        
        Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken = default);
    }
}