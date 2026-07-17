namespace MasterAdmin.Application.DTOs
{
    public record CreateUserResponse(
        int Id,
        string Username,
        string FullName,
        DateTime CreatedAt
    );
}