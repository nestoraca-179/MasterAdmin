using MasterAdmin.Domain.Entities;

namespace MasterAdmin.Application.Ports
{
    public interface IJwtTokenGenerator
    {
        string GenerateToken(User user, int? tenantId = null);
    }
}