using MasterAdmin.Application.DTOs;
using MasterAdmin.Application.Ports;
using MasterAdmin.Application.UseCases.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace MasterAdmin.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly LoginUserQueryHandler _loginHandler;
        private readonly IUserRepository _userRepository;
        private readonly ITenantRepository _tenantRepository;
        private readonly IJwtTokenGenerator _jwtTokenGenerator;

        public AuthController(
            LoginUserQueryHandler loginHandler, 
            IUserRepository userRepository, 
            ITenantRepository tenantRepository,
            IJwtTokenGenerator jwtTokenGenerator
        ) {
            _loginHandler = loginHandler;
            _userRepository = userRepository;
            _tenantRepository = tenantRepository;
            _jwtTokenGenerator = jwtTokenGenerator;
        }

        [HttpPost("login")]
        public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest request, CancellationToken cancellationToken)
        {
            var response = await _loginHandler.Handle(request, cancellationToken);
            return Ok(response);
        }

        [HttpGet("me")]
        [Authorize]
        public IActionResult GetCurrentUser()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var username = User.FindFirst(ClaimTypes.Name)?.Value;
            var fullName = User.FindFirst(ClaimTypes.GivenName)?.Value;

            return Ok(new
            {
                UserId = userId,
                Username = username,
                FullName = fullName
            });
        }

        [HttpPost("select-tenant")]
        public async Task<IActionResult> SelectTenant([FromBody] SelectTenantRequest request)
        {
            // 1. Validate the tenant exists and is active
            var tenant = await _tenantRepository.GetByIdAsync(request.TenantId);
            if (tenant == null || !tenant.IsActive)
                return BadRequest("Tenant not valid or inactive.");

            // 2. Get the current user from the token (already authenticated)
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim))
                return Unauthorized();

            var user = await _userRepository.GetByIdAsync(int.Parse(userIdClaim));
            if (user == null)
                return Unauthorized();

            // 3. Generate a NEW token with the selected tenant claim
            var token = _jwtTokenGenerator.GenerateToken(user, tenant.Id); // Modify the generator to accept tenantId

            // 4. Return the new token
            return Ok(new { Token = token, TenantId = tenant.Id, TenantName = tenant.Name });
        }
    }
}