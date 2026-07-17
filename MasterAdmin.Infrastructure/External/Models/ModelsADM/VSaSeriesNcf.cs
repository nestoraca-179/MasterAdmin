namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class VSaSeriesNcf
{
    public string? Serie { get; set; }

    public string Consecutivo { get; set; } = null!;

    public string CoConsecutivo { get; set; } = null!;

    public bool Usoempresa { get; set; }

    public bool UsoSucursal { get; set; }

    public string? CoEmp { get; set; }

    public string? CoSucur { get; set; }
}
