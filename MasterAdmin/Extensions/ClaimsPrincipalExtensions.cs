using System.Security.Claims;

namespace MasterAdmin.Extensions
{
    public static class ClaimsPrincipalExtensions
    {
        public static int? GetTenantId(this ClaimsPrincipal user)
        {
            var claim = user.FindFirst("TenantId")?.Value;
            if (int.TryParse(claim, out var tenantId))
                return tenantId;

            return null;
        }
    }
}