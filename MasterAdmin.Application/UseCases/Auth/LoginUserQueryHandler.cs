using MasterAdmin.Application.DTOs;
using MasterAdmin.Application.Ports;
using MasterAdmin.Domain.Exceptions;
using MasterAdmin.Domain.Settings;

namespace MasterAdmin.Application.UseCases.Auth
{
    public class LoginUserQueryHandler
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IJwtTokenGenerator _jwtTokenGenerator;
        private readonly JwtSettings _jwtSettings;

        public LoginUserQueryHandler(
            IUserRepository userRepository,
            IPasswordHasher passwordHasher,
            IJwtTokenGenerator jwtTokenGenerator,
            JwtSettings jwtSettings
        ) {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _jwtTokenGenerator = jwtTokenGenerator;
            _jwtSettings = jwtSettings;
        }

        public async Task<LoginResponse> Handle(LoginRequest request, CancellationToken cancellationToken = default)
        {
            var user = await _userRepository.GetByUsernameAsync(request.Username, cancellationToken);
            if (user == null || !_passwordHasher.VerifyPassword(request.Password, user.Password))
                throw new DomainException("User or password is incorrect.");

            if (!user.IsActive)
                throw new DomainException("The user is deactivated.");

            var token = _jwtTokenGenerator.GenerateToken(user);
            var expiration = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationInMinutes);

            return new LoginResponse(token, expiration, user.Username, user.FullName);
        }
    }
}