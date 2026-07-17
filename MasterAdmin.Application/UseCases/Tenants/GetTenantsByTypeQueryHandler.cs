using MasterAdmin.Application.DTOs;
using MasterAdmin.Application.Ports;

public class GetTenantsByTypeQueryHandler
{
    private readonly ITenantRepository _tenantRepository;

    public GetTenantsByTypeQueryHandler(ITenantRepository tenantRepository)
    {
        _tenantRepository = tenantRepository;
    }

    public async Task<IEnumerable<TenantSummary>> Handle(string type, CancellationToken cancellationToken = default)
    {
        var tenants = await _tenantRepository.GetByTypeAsync(type, cancellationToken);
        return tenants.Select(t => new TenantSummary(t.Id, t.Name, t.Type));
    }
}