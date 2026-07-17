namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaDescCategoria
{
    public string CoDesc { get; set; } = null!;

    public string? DesDes { get; set; }

    /// <summary>
    /// Codigo de Categoria
    /// </summary>
    public string CoCat { get; set; } = null!;

    public string TipCli { get; set; } = null!;

    public DateTime? FechaIni { get; set; }

    public DateTime? FechaFin { get; set; }

    /// <summary>
    /// Cantidad Vendida nivel 1
    /// </summary>
    public decimal? Hasta1 { get; set; }

    public decimal? Hasta2 { get; set; }

    public decimal? Hasta3 { get; set; }

    public decimal? Hasta4 { get; set; }

    public decimal? Hasta5 { get; set; }

    public decimal? Porc1 { get; set; }

    public decimal? Porc2 { get; set; }

    public decimal? Porc3 { get; set; }

    public decimal? Porc4 { get; set; }

    public decimal? Porc5 { get; set; }

    public decimal? Porc6 { get; set; }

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

    public virtual SaCatArticulo CoCatNavigation { get; set; } = null!;

    public virtual SaTipoCliente TipCliNavigation { get; set; } = null!;
}
