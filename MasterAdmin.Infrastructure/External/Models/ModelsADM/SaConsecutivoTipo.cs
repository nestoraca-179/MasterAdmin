namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaConsecutivoTipo
{
    /// <summary>
    /// Codigo de la serie (consecutivo)
    /// </summary>
    public string CoConsecutivo { get; set; } = null!;

    /// <summary>
    /// Descripcion de la serie (consecutivo)
    /// </summary>
    public string DesConsecutivo { get; set; } = null!;

    /// <summary>
    /// Indica si la serie es aplicada a nivel de empresa
    /// </summary>
    public bool UsoEmpresa { get; set; }

    /// <summary>
    /// Indica si la serie es aplicada a nivel de sucursal
    /// </summary>
    public bool UsoSucursal { get; set; }

    /// <summary>
    /// I: Inventario, Venta y CxC, C: Caja y Banco, Compra y CxP, T: Tablas Básicas
    /// </summary>
    public string Modulo { get; set; } = null!;

    /// <summary>
    /// nombre de la tabla relacionada a la serie
    /// </summary>
    public string Tabla { get; set; } = null!;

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

    public virtual ICollection<SaConsecutivo> SaConsecutivo { get; set; } = new List<SaConsecutivo>();
}
