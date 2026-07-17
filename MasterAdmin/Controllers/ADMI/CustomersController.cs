using MasterAdmin.Application.Ports;
using MasterAdmin.Infrastructure.External.Contexts;
using MasterAdmin.Infrastructure.External.Models.ModelsAdm;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MasterAdmin.Controllers.ADMI
{
    [Route("api/adm/[controller]")]
    public class CustomersController : ErpControllerBase<AdmDbContext>
    {
        private const string EXPECTED_TYPE = "ADM";

        public CustomersController(IErpContextFactory contextFactory) : base(contextFactory) { }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] int top = 100)
        {
            var context = await GetContextAsync(EXPECTED_TYPE);
            var customers = await context.SaCliente.Take(top).ToListAsync();
            return Ok(customers);
        }

        [HttpPost]
        public async Task<IActionResult> CreateCustomer([FromBody] SaCliente customer)
        {
            var context = await GetContextAsync(EXPECTED_TYPE);
            await context.SaCliente.AddAsync(customer);
            await context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetAll), new { }, customer);
        }
    }
}