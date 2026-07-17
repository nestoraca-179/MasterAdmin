namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaChequera
{
    /// <summary>
    /// Codigo de la chequera
    /// </summary>
    public string CoChra { get; set; } = null!;

    /// <summary>
    /// Descripcion de la chequera
    /// </summary>
    public string ChraDes { get; set; } = null!;

    /// <summary>
    /// Codigo de la cuenta bancaria
    /// </summary>
    public string CodCta { get; set; } = null!;

    /// <summary>
    /// Estado de la chequera. &apos;ACT&apos;=Activa; &apos;INA&apos;=Inactiva; &apos;USA&apos;=Usada; &apos;SUS&apos;=Suspendida.
    /// </summary>
    public string Status { get; set; } = null!;

    /// <summary>
    /// Numero de cheques
    /// </summary>
    public int NumCh { get; set; }

    /// <summary>
    /// Fecha de recepcion
    /// </summary>
    public DateTime? FechaRe { get; set; }

    /// <summary>
    /// Responsable de la chequera
    /// </summary>
    public string? Respons { get; set; }

    /// <summary>
    /// Indica si la chequera esta limitado su uso al responsable
    /// </summary>
    public bool LimUsoRe { get; set; }

    /// <summary>
    /// Campo Adicional
    /// </summary>
    public string? Campo1 { get; set; }

    /// <summary>
    /// Campo Adicional
    /// </summary>
    public string? Campo2 { get; set; }

    /// <summary>
    /// Campo Adicional
    /// </summary>
    public string? Campo3 { get; set; }

    /// <summary>
    /// Campo Adicional
    /// </summary>
    public string? Campo4 { get; set; }

    /// <summary>
    /// Campo Adicional
    /// </summary>
    public string? Campo5 { get; set; }

    /// <summary>
    /// Campo Adicional
    /// </summary>
    public string? Campo6 { get; set; }

    /// <summary>
    /// Campo Adicional
    /// </summary>
    public string? Campo7 { get; set; }

    /// <summary>
    /// Campo Adicional
    /// </summary>
    public string? Campo8 { get; set; }

    /// <summary>
    /// Codigo del usuario que ingreso el registro
    /// </summary>
    public string CoUsIn { get; set; } = null!;

    /// <summary>
    /// Codigo de la sucursal donde fue ingresado el registro
    /// </summary>
    public string? CoSucuIn { get; set; }

    /// <summary>
    /// Fecha de insercion del registro
    /// </summary>
    public DateTime FeUsIn { get; set; }

    /// <summary>
    /// Codigo del usuario que hizo la ultima modificación en el registro
    /// </summary>
    public string CoUsMo { get; set; } = null!;

    /// <summary>
    /// Codigo de la sucursal donde fue modificado por ultima vez el registro
    /// </summary>
    public string? CoSucuMo { get; set; }

    /// <summary>
    /// Fecha de la ultima modificacion del registro
    /// </summary>
    public DateTime FeUsMo { get; set; }

    /// <summary>
    /// Reservado por el sistema
    /// </summary>
    public string? Revisado { get; set; }

    /// <summary>
    /// Reservado por el sistema
    /// </summary>
    public string? Trasnfe { get; set; }

    /// <summary>
    /// Marca de tiempo usada en el control de concurrencia
    /// </summary>
    public byte[] Validador { get; set; } = null!;

    /// <summary>
    /// Identificador Unico
    /// </summary>
    public Guid Rowguid { get; set; }

    public virtual SaCuentaBancaria CodCtaNavigation { get; set; } = null!;

    public virtual ICollection<SaCheque> SaCheque { get; set; } = new List<SaCheque>();
}
