namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaAdiCampo
{
    /// <summary>
    /// Codigo de grupo de campos adicionales
    /// </summary>
    public string CoAdigrupo { get; set; } = null!;

    /// <summary>
    /// Codigo de campo adicional
    /// </summary>
    public string CoAdicampo { get; set; } = null!;

    /// <summary>
    /// Descripcion de campo adicional
    /// </summary>
    public string? DesAdicampo { get; set; }

    /// <summary>
    /// Tipo de dato 1: Alfanumerico, 2: Fecha, 3: Numerico, 4: Entero (fijo=TDA)
    /// </summary>
    public int Tipo { get; set; }

    /// <summary>
    /// Valor tipo alfanumerico (string)
    /// </summary>
    public string? ValStr { get; set; }

    /// <summary>
    /// Valor tipo decimal
    /// </summary>
    public decimal? ValDecimal { get; set; }

    /// <summary>
    /// Valor tipo fecha
    /// </summary>
    public DateTime? ValFecha { get; set; }

    /// <summary>
    /// Valor tipo entero
    /// </summary>
    public int? ValEntero { get; set; }

    /// <summary>
    /// Registro del sistema
    /// </summary>
    public bool Fijo { get; set; }

    /// <summary>
    /// Observacion
    /// </summary>
    public string? Observacion { get; set; }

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

    public virtual SaAdiGrupo CoAdigrupoNavigation { get; set; } = null!;
}
