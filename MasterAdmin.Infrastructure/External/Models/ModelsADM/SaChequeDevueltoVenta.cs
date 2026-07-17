namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaChequeDevueltoVenta
{
    public string CoCheqDev { get; set; } = null!;

    public string? DesCheqDev { get; set; }

    public string CoCli { get; set; } = null!;

    public DateTime Fecha { get; set; }

    public string NumDoc { get; set; } = null!;

    public bool IncluyeImp { get; set; }

    public string? CodCaja { get; set; }

    public string? CoTipoDoc { get; set; }

    public string? CoVen { get; set; }

    public string? NroDoc { get; set; }

    public decimal MontDoc { get; set; }

    public DateTime FecCheq { get; set; }

    public string? CoBan { get; set; }

    public string? TipImp { get; set; }

    public bool Procesado { get; set; }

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
    /// Marca de tiempo usada en el control de concurrencia
    /// </summary>
    public byte[] Validador { get; set; } = null!;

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
    /// Identificador Unico
    /// </summary>
    public Guid Rowguid { get; set; }

    /// <summary>
    /// 0 para Manual, 1 para Automatico
    /// </summary>
    public bool Automatico { get; set; }

    public string? CodCta { get; set; }

    public virtual SaCliente CoCliNavigation { get; set; } = null!;

    public virtual SaDocumentoVenta? SaDocumentoVenta { get; set; }
}
