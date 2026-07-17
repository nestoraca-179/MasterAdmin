using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MasterAdmin.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TenantsController : ControllerBase
    {
        private readonly GetTenantsByTypeQueryHandler _getByTypeHandler;

        public TenantsController(GetTenantsByTypeQueryHandler getByTypeHandler)
        {
            _getByTypeHandler = getByTypeHandler;
        }

        [HttpGet("type/{type}")]
        public async Task<IActionResult> GetTenantsByType(string type, CancellationToken cancellationToken)
        {
            if (string.IsNullOrEmpty(type) || !new[] { "ADM", "CON", "NOM" }.Contains(type.ToUpper()))
                return BadRequest("Invalid tenant type. Must be ADM, CON, or NOM.");

            var tenants = await _getByTypeHandler.Handle(type.ToUpper(), cancellationToken);
            return Ok(tenants);
        }
    }
}