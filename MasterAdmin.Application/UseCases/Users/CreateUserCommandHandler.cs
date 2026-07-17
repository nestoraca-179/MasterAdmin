using FluentValidation;
using MasterAdmin.Application.DTOs;
using MasterAdmin.Application.Ports;
using MasterAdmin.Domain.Entities;
using MasterAdmin.Domain.Exceptions;

namespace MasterAdmin.Application.UseCases.Users
{
    public class CreateUserCommandHandler
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IAuditLogRepository _auditLogRepository;
        private readonly IValidator<CreateUserRequest> _validator;

        public CreateUserCommandHandler(
            IUserRepository userRepository, 
            IPasswordHasher passwordHasher, 
            IAuditLogRepository auditLogRepository,
            IValidator<CreateUserRequest> validator
        ) {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _auditLogRepository = auditLogRepository;
            _validator = validator;
        }

        public async Task<CreateUserResponse> Handle(CreateUserRequest request, CancellationToken cancellationToken = default)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
                throw new ValidationException(validationResult.Errors);

            if (await _userRepository.ExistsByUsernameAsync(request.Username, cancellationToken))
                throw new DomainException($"Username '{request.Username}' is already taken.");

            if (!string.IsNullOrEmpty(request.Email) && await _userRepository.ExistsByEmailAsync(request.Email, cancellationToken))
                throw new DomainException($"Email '{request.Email}' is already registered.");

            var passwordHash = _passwordHasher.HashPassword(request.Password);
            var user = new User(request.Username, passwordHash, request.FullName, request.Email);
            await _userRepository.AddAsync(user, cancellationToken);

            var log = new AuditLog(user.Username, "create-user", $"Usuario creado con FullName: {user.FullName}", "0.0.0.0");
            await _auditLogRepository.AddAsync(log, cancellationToken);

            CreateUserResponse response = new(user.Id, user.Username, user.FullName, user.CreatedAt);
            return response;
        }
    }
}