using MasterAdmin.Domain.Entities;

namespace MasterAdmin.Application.Ports
{
    public interface IAuditLogRepository
    {
        Task AddAsync(AuditLog log, CancellationToken cancellationToken = default);
    }
}