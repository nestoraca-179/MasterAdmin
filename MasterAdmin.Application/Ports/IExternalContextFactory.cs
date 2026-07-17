using Microsoft.EntityFrameworkCore;

namespace MasterAdmin.Application.Ports
{
    public interface IErpContextFactory
    {
        Task<DbContext> CreateContextAsync(int tenantId, CancellationToken cancellationToken = default);
    }
}