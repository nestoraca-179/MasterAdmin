namespace MasterAdmin.Infrastructure.External.Models.ModelsNom;

public partial class Snreqpers
{
    /// <summary>
    /// Código de la requisición de personal
    /// </summary>
    public int CoReqpers { get; set; }

    /// <summary>
    /// Fecha de registro de la requisición de personal
    /// </summary>
    public DateTime FechaReg { get; set; }

    /// <summary>
    /// Descripción de la requisición de personal
    /// </summary>
    public string DesReqpers { get; set; } = null!;

    /// <summary>
    /// Solicitante de la requisición de personal
    /// </summary>
    public string CoSolic { get; set; } = null!;

    /// <summary>
    /// Motivo de la solicitud de la requisición de personal
    /// </summary>
    public int MotivoSolic { get; set; }

    /// <summary>
    /// Tipo de contrato del candidato de la requisición de personal
    /// </summary>
    public int TipoCont { get; set; }

    /// <summary>
    /// Cantidad de la requisición de personal
    /// </summary>
    public int Cantidad { get; set; }

    /// <summary>
    /// Código del cargo solicitado en la requisición de personal
    /// </summary>
    public string CoCargo { get; set; } = null!;

    /// <summary>
    /// Código del departamento solicitado en la requisición de personal
    /// </summary>
    public string CoDepart { get; set; } = null!;

    /// <summary>
    /// Código del departamento solicitado en la requisición de personal
    /// </summary>
    public string CoUbicacion { get; set; } = null!;

    /// <summary>
    /// Fecha deseada de la requisición de personal
    /// </summary>
    public DateTime FechaDes { get; set; }

    /// <summary>
    /// Comentarios de la requisición de personal
    /// </summary>
    public string? Comentarios { get; set; }

    /// <summary>
    /// Tipo para el estatus de la requisición de personal
    /// </summary>
    public int EstatusTipo { get; set; }

    /// <summary>
    /// Fecha para el estatus de la requisición de personal
    /// </summary>
    public DateTime? EstatusFe { get; set; }

    /// <summary>
    /// Comentarios para el estatus de la requisición de personal
    /// </summary>
    public string? EstatusCom { get; set; }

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
    /// Código del usuario que hizo la última modificación en el registro.
    /// </summary>
    public string CoUsMo { get; set; } = null!;

    /// <summary>
    /// Fecha de la última modificación del registro.
    /// </summary>
    public DateTime FeUsMo { get; set; }

    /// <summary>
    /// Transferido.Identificador de que el registro se encuentra transferido.(no se encuentra actualmente en uso).
    /// </summary>
    public string? Trasnfe { get; set; }

    /// <summary>
    /// Revisado.Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso).
    /// </summary>
    public string? Revisado { get; set; }

    /// <summary>
    /// Uso interno para manejo de concurrencia.
    /// </summary>
    public byte[] Validador { get; set; } = null!;

    public virtual Sncargo CoCargoNavigation { get; set; } = null!;

    public virtual Sndepart CoDepartNavigation { get; set; } = null!;

    public virtual Snemple CoSolicNavigation { get; set; } = null!;

    public virtual Snubicacion CoUbicacionNavigation { get; set; } = null!;

    public virtual ICollection<SnreqpersAsp> SnreqpersAsp { get; set; } = new List<SnreqpersAsp>();

    public virtual SnreqpersCo? SnreqpersCo { get; set; }

    public virtual SnreqpersEv? SnreqpersEv { get; set; }
}
