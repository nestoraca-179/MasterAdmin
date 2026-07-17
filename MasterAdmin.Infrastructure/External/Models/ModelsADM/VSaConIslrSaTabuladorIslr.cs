namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class VSaConIslrSaTabuladorIslr
{
    public string CoTab { get; set; } = null!;

    public string CoIslr { get; set; } = null!;

    public string IslrDes { get; set; } = null!;

    public string? IslrDeslarga { get; set; }

    public decimal PorcImp { get; set; }

    public decimal PorcRet { get; set; }

    public decimal Sustraen { get; set; }

    public string? Numeral { get; set; }

    public string? Literal { get; set; }
}
