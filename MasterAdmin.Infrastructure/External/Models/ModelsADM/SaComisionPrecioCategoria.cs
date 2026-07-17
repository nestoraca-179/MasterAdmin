namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaComisionPrecioCategoria
{
    /// <summary>
    /// Codigo de la comisision por nivel de precio
    /// </summary>
    public string CoComip { get; set; } = null!;

    /// <summary>
    /// Descripcion de la comisision por nivel de precio
    /// </summary>
    public string? DesComip { get; set; }

    /// <summary>
    /// Codigo de Categoria
    /// </summary>
    public string CoCat { get; set; } = null!;

    /// <summary>
    /// Codigo del tipo de precio
    /// </summary>
    public string? CoPrecio { get; set; }

    /// <summary>
    /// Tipo de Vendedor. A: Tipo A, B: Tipo B, C: Tipo C, D: Tipo D, E: Tipo E, F: Tipo F, G: Tipo G, H: Tipo H, I: Tipo I, J: Tipo J (fijo = VTI)
    /// </summary>
    public string TipoVen { get; set; } = null!;

    public string AplicaEn { get; set; } = null!;

    /// <summary>
    /// Cantidad Vendida nivel 1
    /// </summary>
    public decimal Hasta1 { get; set; }

    /// <summary>
    /// Cantidad Vendida nivel 2
    /// </summary>
    public decimal Hasta2 { get; set; }

    /// <summary>
    /// Cantidad Vendida nivel 3
    /// </summary>
    public decimal Hasta3 { get; set; }

    /// <summary>
    /// Cantidad Vendida nivel 4
    /// </summary>
    public decimal Hasta4 { get; set; }

    /// <summary>
    /// Cantidad Vendida nivel 5
    /// </summary>
    public decimal Hasta5 { get; set; }

    /// <summary>
    /// Porcentaje de comision nivel 1
    /// </summary>
    public decimal Porc1 { get; set; }

    /// <summary>
    /// Porcentaje de comision nivel 2
    /// </summary>
    public decimal Porc2 { get; set; }

    /// <summary>
    /// Porcentaje de comision nivel 3
    /// </summary>
    public decimal Porc3 { get; set; }

    /// <summary>
    /// Porcentaje de comision nivel 4
    /// </summary>
    public decimal Porc4 { get; set; }

    /// <summary>
    /// Porcentaje de comision nivel 5
    /// </summary>
    public decimal Porc5 { get; set; }

    /// <summary>
    /// Porcentaje de comision nivel 6
    /// </summary>
    public decimal Porc6 { get; set; }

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
    /// Fecha de insercion del registro
    /// </summary>
    public DateTime FeUsIn { get; set; }

    /// <summary>
    /// Codigo del usuario que hizo la ultima modificación en el registro
    /// </summary>
    public string CoUsMo { get; set; } = null!;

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
    /// Codigo de la sucursal donde fue ingresado el registro
    /// </summary>
    public string? CoSucuIn { get; set; }

    /// <summary>
    /// Codigo de la sucursal donde fue modificado por ultima vez el registro
    /// </summary>
    public string? CoSucuMo { get; set; }

    /// <summary>
    /// Identificador Unico
    /// </summary>
    public Guid Rowguid { get; set; }

    public virtual SaCatArticulo CoCatNavigation { get; set; } = null!;

    public virtual SaTipoPrecio? CoPrecioNavigation { get; set; }
}
