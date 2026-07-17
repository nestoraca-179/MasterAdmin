namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaBanco
{
    /// <summary>
    /// Código del banco asociado al documento
    /// </summary>
    public string CoBan { get; set; } = null!;

    /// <summary>
    /// Descripcion del banco
    /// </summary>
    public string DesBan { get; set; } = null!;

    /// <summary>
    /// Información de los numeros telefonicos
    /// </summary>
    public string? Telefonos { get; set; }

    /// <summary>
    /// Días de diferimiento para cheques del mismo banco y misma plaza 
    /// </summary>
    public int Plazo1 { get; set; }

    /// <summary>
    /// Días de diferimiento para cheques del mismo banco y diferente plaza
    /// </summary>
    public int Plazo2 { get; set; }

    /// <summary>
    /// Días de diferimiento para cheques de diferente banco y misma plaza
    /// </summary>
    public int Plazo3 { get; set; }

    /// <summary>
    /// Días de diferimiento para cheques de diferente banco y diferente plaza
    /// </summary>
    public int Plazo4 { get; set; }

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

    public decimal? ComisMismoBanco { get; set; }

    public decimal? ComisOtrosBancos { get; set; }

    public virtual ICollection<SaCobroTpreng> SaCobroTpreng { get; set; } = new List<SaCobroTpreng>();

    public virtual ICollection<SaCuentaBancaria> SaCuentaBancaria { get; set; } = new List<SaCuentaBancaria>();

    public virtual ICollection<SaMovimientoCaja> SaMovimientoCaja { get; set; } = new List<SaMovimientoCaja>();

    public virtual SaParametroConc? SaParametroConc { get; set; }
}
