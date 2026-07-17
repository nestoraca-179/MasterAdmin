using MasterAdmin.Application.DTOs;
using MasterAdmin.Application.UseCases.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MasterAdmin.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly CreateUserCommandHandler _createUserHandler;

        public UsersController(CreateUserCommandHandler createUserHandler)
        {
            _createUserHandler = createUserHandler;
        }

        [HttpPost]
        public async Task<IActionResult> CreateUser([FromBody] CreateUserRequest request, CancellationToken cancellationToken)
        {
            var result = await _createUserHandler.Handle(request, cancellationToken);
            return CreatedAtAction(nameof(CreateUser), new { id = result.Id }, result);
        }
    }
}