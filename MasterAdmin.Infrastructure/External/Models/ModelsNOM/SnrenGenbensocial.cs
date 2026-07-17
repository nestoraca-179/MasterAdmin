namespace MasterAdmin.Infrastructure.External.Models.ModelsNom;

public partial class SnrenGenbensocial
{
    public int CoGenbensocial { get; set; }

    public int RengNum { get; set; }

    public string CoBensocial { get; set; } = null!;

    public string CoTipobensoc { get; set; } = null!;

    public string? CoEmpserv { get; set; }

    public string CodEmp { get; set; } = null!;

    public DateTime Fechaemision { get; set; }

    public string? NroDoc { get; set; }

    public decimal Monto { get; set; }

    public int? MovNum { get; set; }

    public int? OrdeNum { get; set; }

    public string? MovNum2 { get; set; }

    public string? OrdeNum2 { get; set; }

    /// <summary>
    /// Código del beneficiario. Este campo forma parte de la información administrativa del registro.
    /// </summary>
    public string? CodBen { get; set; }

    /// <summary>
    /// Código de la cuenta de ingreso. Este campo forma parte de la información administrativa del registro.
    /// </summary>
    public string? CoIngr { get; set; }

    /// <summary>
    /// Código de la cuenta bancaria. Este campo forma parte de la información administrativa del registro.
    /// </summary>
    public string? CodCta { get; set; }

    /// <summary>
    /// Código de la caja. Este campo forma parte de la información administrativa del registro.
    /// </summary>
    public string? CodCaja { get; set; }

    /// <summary>
    /// Código de la forma de pago. Este campo forma parte de la información administrativa del registro.
    /// </summary>
    public string? FormaPag { get; set; }

    /// <summary>
    /// Número de cheque. Identifica el número que se le colocará en la orden de pago al ser transferido el recibo de pago al sistema administrativo.
    /// </summary>
    public string? CheqNum { get; set; }

    /// <summary>
    /// Código de la sucursal. Este campo forma parte de la información administrativa del registro.
    /// </summary>
    public string? CodSuc { get; set; }

    public string CoUsIn { get; set; } = null!;

    public DateTime FeUsIn { get; set; }

    public string CoUsMo { get; set; } = null!;

    public DateTime FeUsMo { get; set; }

    public string? Trasnfe { get; set; }

    public string? Revisado { get; set; }

    public byte[] Validador { get; set; } = null!;

    public string? DisCen { get; set; }

    public virtual Snbensocial CoBensocialNavigation { get; set; } = null!;

    public virtual Snempserv? CoEmpservNavigation { get; set; }

    public virtual Sngenbensocial CoGenbensocialNavigation { get; set; } = null!;

    public virtual Sntipobensoc CoTipobensocNavigation { get; set; } = null!;

    public virtual Snemple CodEmpNavigation { get; set; } = null!;
}
