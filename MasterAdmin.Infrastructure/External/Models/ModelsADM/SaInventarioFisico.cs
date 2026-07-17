namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaInventarioFisico
{
    /// <summary>
    /// Campo identificador del Inventario fisico
    /// </summary>
    public string CoInvfisico { get; set; } = null!;

    /// <summary>
    /// Descripción del inventario fisico
    /// </summary>
    public string? DesInvfisico { get; set; }

    /// <summary>
    /// Codigo del almacen
    /// </summary>
    public string? CoAlma { get; set; }

    /// <summary>
    /// Fecha y Hora de inicio del inventario fisico
    /// </summary>
    public DateTime Inicio { get; set; }

    /// <summary>
    /// Fecha y Hora de cierre del inventario fisico
    /// </summary>
    public DateTime? Cierre { get; set; }

    /// <summary>
    /// Indica si los articulos no ingresados en el inventario se colocaran en cero (0)
    /// </summary>
    public bool ArtCero { get; set; }

    /// <summary>
    /// indica el numero de ajuste generado por las diferencias en el inventario
    /// </summary>
    public string? AjueNum { get; set; }

    /// <summary>
    /// Tipo de Ajuste de Entrada
    /// </summary>
    public string? CoTipoEnt { get; set; }

    /// <summary>
    /// Tipo de Ajuste de Salida
    /// </summary>
    public string? CoTipoSal { get; set; }

    /// <summary>
    /// indica si el inventario esta o no cerrado. Cerrado (True), Iniciado (False)
    /// </summary>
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

    public virtual SaAlmacen? CoAlmaNavigation { get; set; }

    public virtual SaTipoAjuste? CoTipoEntNavigation { get; set; }

    public virtual SaTipoAjuste? CoTipoSalNavigation { get; set; }

    public virtual ICollection<SaAjuste> SaAjuste { get; set; } = new List<SaAjuste>();

    public virtual ICollection<SaResInventario> SaResInventario { get; set; } = new List<SaResInventario>();
}
