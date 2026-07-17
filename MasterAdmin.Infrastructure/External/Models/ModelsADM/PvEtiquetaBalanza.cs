namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class PvEtiquetaBalanza
{
    /// <summary>
    /// Código de la etiqueta
    /// </summary>
    public string CoEtiqueta { get; set; } = null!;

    /// <summary>
    /// Decripción de la etiqueta
    /// </summary>
    public string DesEtiqueta { get; set; } = null!;

    /// <summary>
    /// Número de dígitos del prefijo de la etiqueta
    /// </summary>
    public int Pre { get; set; }

    /// <summary>
    /// Número de dígitos del código de la etiqueta
    /// </summary>
    public int Cod { get; set; }

    /// <summary>
    /// Número de dígitos del sufijo de la etiqueta
    /// </summary>
    public int Suf { get; set; }

    /// <summary>
    /// Número de dígitos enteros de la etiqueta
    /// </summary>
    public int Ent { get; set; }

    /// <summary>
    /// Número de dígitos decimales de la etiqueta
    /// </summary>
    public int Dec { get; set; }

    /// <summary>
    /// Número de dígitos adicionales de la etiqueta
    /// </summary>
    public int Adic { get; set; }

    /// <summary>
    /// Identifica si esta Activo
    /// </summary>
    public bool? Activo { get; set; }

    /// <summary>
    /// Determina si la etiqueta de la balanza es para peso o precio
    /// </summary>
    public string? PesoPrecio { get; set; }

    /// <summary>
    /// Campo Adicional 4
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
    /// Código del usuario que ingresó el registro
    /// </summary>
    public string CoUsIn { get; set; } = null!;

    /// <summary>
    /// Código de la sucursal donde fue ingresado el registro
    /// </summary>
    public string? CoSucuIn { get; set; }

    /// <summary>
    /// Fecha de inserción del registro
    /// </summary>
    public DateTime FeUsIn { get; set; }

    /// <summary>
    /// Código del usuario que hizo la última modificación en el registro
    /// </summary>
    public string CoUsMo { get; set; } = null!;

    /// <summary>
    /// Código de la sucursal donde fue modificado por última vez el registro
    /// </summary>
    public string? CoSucuMo { get; set; }

    /// <summary>
    /// Fecha de la última modificación del registro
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
    /// Reservado por el sistema
    /// </summary>
    public byte[] Validador { get; set; } = null!;

    /// <summary>
    /// Identificador único
    /// </summary>
    public Guid Rowguid { get; set; }
}
