namespace MasterAdmin.Application.DTOs
{
    public record CreateUserRequest(
        string Username,
        string Password,
        string FullName,
        string? Email
    );
}