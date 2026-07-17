namespace MasterAdmin.Application.DTOs
{
    public record LoginResponse(
        string Token,
        DateTime Expiration,
        string Username,
        string FullName
    );
}