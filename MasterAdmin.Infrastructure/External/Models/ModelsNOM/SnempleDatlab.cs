namespace MasterAdmin.Infrastructure.External.Models.ModelsNom;

public partial class SnempleDatlab
{
    public string CodEmp { get; set; } = null!;

    public bool EtniaIndigena { get; set; }

    public bool EnfOcup { get; set; }

    public bool DiscAuditiva { get; set; }

    public bool DiscVisual { get; set; }

    public bool DiscIntelectual { get; set; }

    public bool DiscMental { get; set; }

    public bool DiscMuscEsq { get; set; }

    public bool DiscAccidTrabajo { get; set; }

    public string? DiscOtra { get; set; }

    public int TipoTrabajador { get; set; }

    public int TipoJornada { get; set; }

    public decimal? IngresoPromedio { get; set; }

    public string? Especializacion { get; set; }

    public decimal? HorasLaboradas { get; set; }

    public decimal? HorasExtras { get; set; }

    public decimal? HorasNocturnas { get; set; }

    public bool LaboraDomingo { get; set; }

    public string? Ocupacion { get; set; }

    public string? Subproceso { get; set; }

    public int? CargaFamiliar { get; set; }

    public int NumHijosBenef { get; set; }

    public decimal? MontoMenEduc { get; set; }

    public bool FamiliarDisc { get; set; }

    public bool Embarazada { get; set; }

    /// <summary>
    /// Campo Adicional 1. Campo adicional 1 que es mostrado en la carpeta de adicionales de la pantalla.
    /// </summary>
    public string? Campo1 { get; set; }

    /// <summary>
    /// Campo Adicional 2. Campo adicional 2 que es mostrado en la carpeta de adicionales de la pantalla.
    /// </summary>
    public string? Campo2 { get; set; }

    /// <summary>
    /// Campo Adicional 3. Campo adicional 3 que es mostrado en la carpeta de adicionales de la pantalla.
    /// </summary>
    public string? Campo3 { get; set; }

    /// <summary>
    /// Campo Adicional 4. Campo adicional 4 que es mostrado en la carpeta de adicionales de la pantalla.
    /// </summary>
    public string? Campo4 { get; set; }

    /// <summary>
    /// Campo Adicional 5. Campo adicional 5 que es mostrado en la carpeta de adicionales de la pantalla.
    /// </summary>
    public string? Campo5 { get; set; }

    /// <summary>
    /// Campo Adicional 6. Campo adicional 6 que es mostrado en la carpeta de adicionales de la pantalla.
    /// </summary>
    public string? Campo6 { get; set; }

    /// <summary>
    /// Campo Adicional 7. Campo adicional 7 que es mostrado en la carpeta de adicionales de la pantalla.
    /// </summary>
    public string? Campo7 { get; set; }

    /// <summary>
    /// Campo Adicional 8. Campo adicional 8 que es mostrado en la carpeta de adicionales de la pantalla.
    /// </summary>
    public string? Campo8 { get; set; }

    /// <summary>
    /// Código del usuario que incluyó el registro.
    /// </summary>
    public string CoUsIn { get; set; } = null!;

    /// <summary>
    /// Fecha de inclusión del registro.
    /// </summary>
    public DateTime FeUsIn { get; set; }

    /// <summary>
    /// co_us_mo
    /// </summary>
    public string CoUsMo { get; set; } = null!;

    /// <summary>
    /// Fecha de la última modificación del registro.
    /// </summary>
    public DateTime FeUsMo { get; set; }

    /// <summary>
    /// Transferido. Identificador que el registro se encuentra transferido. (no se encuentra actualmente en uso)
    /// </summary>
    public string? Trasnfe { get; set; }

    /// <summary>
    /// Revisado. Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso)
    /// </summary>
    public string? Revisado { get; set; }

    public byte[] Validador { get; set; } = null!;

    public virtual Snemple CodEmpNavigation { get; set; } = null!;
}
