using MasterAdmin.Application.Ports;
using MasterAdmin.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MasterAdmin.Controllers
{
    [Authorize]
    [ApiController]
    public abstract class ErpControllerBase<TContext> : ControllerBase where TContext : DbContext
    {
        protected readonly IErpContextFactory _contextFactory;

        protected ErpControllerBase(IErpContextFactory contextFactory)
        {
            _contextFactory = contextFactory;
        }

        protected async Task<TContext> GetContextAsync(string expectedType, CancellationToken cancellationToken = default)
        {
            var tenantId = GetTenantId();
            return await GetContextAsync(tenantId, expectedType, cancellationToken);
        }

        /// <summary>
        /// Get the context for the specified tenant ID and ensure it is of the expected type.
        /// </summary>
        protected async Task<TContext> GetContextAsync(int tenantId, string expectedType, CancellationToken cancellationToken = default)
        {
            var context = await _contextFactory.CreateContextAsync(tenantId, cancellationToken);
            if (context is not TContext typedContext)
                throw new InvalidOperationException($"The tenant with ID {tenantId} is not of type {expectedType}.");

            return typedContext;
        }

        protected int GetTenantId()
        {
            var tenantId = User.GetTenantId();
            if (!tenantId.HasValue)
                throw new UnauthorizedAccessException("Tenant not selected.");

            return tenantId.Value;
        }
    }
}