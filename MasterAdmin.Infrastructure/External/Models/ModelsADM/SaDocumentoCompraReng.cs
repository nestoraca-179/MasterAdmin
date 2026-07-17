namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaDocumentoCompraReng
{
    /// <summary>
    /// Numero de Renglon
    /// </summary>
    public int RengNum { get; set; }

    public string CoTipoDoc { get; set; } = null!;

    public string NroDoc { get; set; } = null!;

    /// <summary>
    /// Codigo del articulo
    /// </summary>
    public string? CoArt { get; set; }

    /// <summary>
    /// Descripcion adicional del articulo
    /// </summary>
    public string? DesArt { get; set; }

    public string? CoAlma { get; set; }

    /// <summary>
    /// Codigo de la unidad
    /// </summary>
    public string? CoUni { get; set; }

    public decimal CostoAdi1 { get; set; }

    public decimal CostoAdi2 { get; set; }

    public decimal CostoAdi3 { get; set; }

    /// <summary>
    /// Total artículos del documento en encabezados o total de artículos comprados o vendidos en renglones
    /// </summary>
    public decimal TotalArt { get; set; }

    /// <summary>
    /// Costo unitario
    /// </summary>
    public decimal CostUnit { get; set; }

    /// <summary>
    /// Costo unitario en otra moneda (reservado para futuras implementaciones)
    /// </summary>
    public decimal CostUnitOm { get; set; }

    /// <summary>
    /// Monto neto del renglon
    /// </summary>
    public decimal RengNeto { get; set; }

    /// <summary>
    /// Tipo de impuesto (1) aplicado
    /// </summary>
    public string? TipoImp { get; set; }

    /// <summary>
    /// Tipo de impuesto (2) aplicado
    /// </summary>
    public string? TipoImp2 { get; set; }

    /// <summary>
    /// Tipo de impuesto (3) aplicado
    /// </summary>
    public string? TipoImp3 { get; set; }

    /// <summary>
    /// Porcentaje de impuesto (1) aplicado
    /// </summary>
    public decimal PorcImp { get; set; }

    /// <summary>
    /// Porcentaje de impuesto (2) aplicado
    /// </summary>
    public decimal PorcImp2 { get; set; }

    /// <summary>
    /// Porcentaje de impuesto (3) aplicado
    /// </summary>
    public decimal PorcImp3 { get; set; }

    /// <summary>
    /// Monto de impuesto (1) aplicado
    /// </summary>
    public decimal MontoImp { get; set; }

    /// <summary>
    /// Monto de impuesto (2) aplicado
    /// </summary>
    public decimal MontoImp2 { get; set; }

    /// <summary>
    /// Monto de impuesto (3) aplicado
    /// </summary>
    public decimal MontoImp3 { get; set; }

    public string? PorcDesc { get; set; }

    public decimal MontoDesc { get; set; }

    public decimal MontoDescGlob { get; set; }

    public decimal MontoImpAfecGlob { get; set; }

    public decimal MontoImp2AfecGlob { get; set; }

    public decimal MontoImp3AfecGlob { get; set; }

    public decimal MontoRecaGlob { get; set; }

    public decimal Otros { get; set; }

    public decimal Otros1Glob { get; set; }

    public decimal Otros2Glob { get; set; }

    public decimal Otros3Glob { get; set; }

    /// <summary>
    /// Informacion Contable: cuenta contable, cuenta de gasto, distribucion de centro de costo (formato XML)
    /// </summary>
    public string? DisCen { get; set; }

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

    public virtual SaArtUnidad? SaArtUnidad { get; set; }

    public virtual SaDocumentoCompra SaDocumentoCompra { get; set; } = null!;
}
