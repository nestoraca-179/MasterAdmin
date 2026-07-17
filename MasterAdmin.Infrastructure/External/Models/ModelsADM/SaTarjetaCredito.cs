namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaTarjetaCredito
{
    /// <summary>
    /// Código de la Tarjeta
    /// </summary>
    public string CoTar { get; set; } = null!;

    /// <summary>
    /// Descripción de la Tarjeta
    /// </summary>
    public string DesTar { get; set; } = null!;

    /// <summary>
    /// Información sobre telefonos
    /// </summary>
    public string? Telefono { get; set; }

    /// <summary>
    /// Porcentaje de Comisión de la Tarjeta
    /// </summary>
    public decimal Comision { get; set; }

    /// <summary>
    /// Porcentaje de Impuesto de la Tarjeta
    /// </summary>
    public decimal Impuesto { get; set; }

    /// <summary>
    /// Porcentaje de recargo
    /// </summary>
    public decimal Recargo { get; set; }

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

    public virtual PvTarjetaCreditoExt? PvTarjetaCreditoExt { get; set; }

    public virtual ICollection<SaCobroTpreng> SaCobroTpreng { get; set; } = new List<SaCobroTpreng>();

    public virtual ICollection<SaMovimientoCaja> SaMovimientoCaja { get; set; } = new List<SaMovimientoCaja>();
}
