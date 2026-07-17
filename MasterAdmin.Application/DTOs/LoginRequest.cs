namespace MasterAdmin.Application.DTOs
{
    public record LoginRequest(
        string Username,
        string Password
    );
}