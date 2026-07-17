namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaPlantillaCompraReq
{
    public Guid RowguidPlantillaCompra { get; set; }

    public string CoUbicacion { get; set; } = null!;

    public string? Autorizado { get; set; }

    public string? Descripcion { get; set; }

    public string? Responsable { get; set; }

    public string? Email { get; set; }

    public DateTime? Fecha { get; set; }

    /// <summary>
    /// 0 = sin procesar, 1 = parcialmente procesado, 2 = procesado
    /// </summary>
    public string Estatus { get; set; } = null!;

    public string? Telefono { get; set; }

    public string? Direccion { get; set; }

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

    public virtual SaUbicacion CoUbicacionNavigation { get; set; } = null!;

    public virtual SaPlantillaCompra RowguidPlantillaCompraNavigation { get; set; } = null!;
}
