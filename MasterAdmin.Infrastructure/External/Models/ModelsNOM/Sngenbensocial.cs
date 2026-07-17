namespace MasterAdmin.Infrastructure.External.Models.ModelsNom;

public partial class Sngenbensocial
{
    public int CoGenbensocial { get; set; }

    public string Descripcion { get; set; } = null!;

    public string CoCont { get; set; } = null!;

    public string? CoDepart { get; set; }

    public string? CoUbicacion { get; set; }

    public string? CodEmp { get; set; }

    public string? CoTipobensoc { get; set; }

    public int? InteNum { get; set; }

    public DateTime FecEmis { get; set; }

    public string? Campo1 { get; set; }

    public string? Campo2 { get; set; }

    public string? Campo3 { get; set; }

    public string? Campo4 { get; set; }

    public string? Campo5 { get; set; }

    public string? Campo6 { get; set; }

    public string? Campo7 { get; set; }

    public string? Campo8 { get; set; }

    public string CoUsIn { get; set; } = null!;

    public DateTime FeUsIn { get; set; }

    public string CoUsMo { get; set; } = null!;

    public DateTime FeUsMo { get; set; }

    public string? Trasnfe { get; set; }

    public string? Revisado { get; set; }

    public byte[] Validador { get; set; } = null!;

    public bool Cerrado { get; set; }

    public DateTime? Feccom { get; set; }

    public int Numcom { get; set; }

    public virtual Sncont CoContNavigation { get; set; } = null!;

    public virtual Sndepart? CoDepartNavigation { get; set; }

    public virtual Sntipobensoc? CoTipobensocNavigation { get; set; }

    public virtual Snubicacion? CoUbicacionNavigation { get; set; }

    public virtual Snemple? CodEmpNavigation { get; set; }

    public virtual ICollection<Snintegr> Snintegr { get; set; } = new List<Snintegr>();

    public virtual ICollection<SnrenGenbensocial> SnrenGenbensocial { get; set; } = new List<SnrenGenbensocial>();
}
