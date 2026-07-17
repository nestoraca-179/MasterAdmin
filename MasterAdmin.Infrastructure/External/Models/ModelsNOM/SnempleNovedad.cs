namespace MasterAdmin.Infrastructure.External.Models.ModelsNom;

public partial class SnempleNovedad
{
    public string CodEmp { get; set; } = null!;

    public DateTime Fecha { get; set; }

    public Guid Rowguid { get; set; }

    public string? Cadenaold { get; set; }

    public string? Cadenanew { get; set; }

    public DateTime? Fechaold { get; set; }

    public DateTime? Fechanew { get; set; }

    public decimal? Decimalold { get; set; }

    public decimal? Decimalnew { get; set; }

    public string Tiponovedad { get; set; } = null!;

    public string CoUsIn { get; set; } = null!;

    public DateTime FeUsIn { get; set; }

    public string CoUsMo { get; set; } = null!;

    public DateTime FeUsMo { get; set; }

    public string? Trasnfe { get; set; }

    public string? Revisado { get; set; }

    public string? Comentario { get; set; }

    public virtual Snemple CodEmpNavigation { get; set; } = null!;
}
