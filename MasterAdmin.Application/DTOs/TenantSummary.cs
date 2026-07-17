namespace MasterAdmin.Application.DTOs
{
    public record TenantSummary(
        int Id,
        string Name,
        string Type
    );
}