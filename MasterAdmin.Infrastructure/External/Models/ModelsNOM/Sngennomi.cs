namespace MasterAdmin.Infrastructure.External.Models.ModelsNom;

public partial class Sngennomi
{
    /// <summary>
    /// Código de la generación de Nómina
    /// </summary>
    public int CoGennomi { get; set; }

    /// <summary>
    /// Descripción de la generación de Nómina
    /// </summary>
    public string? DesGennomi { get; set; }

    /// <summary>
    /// Código del contrato. Este campo se relaciona a la tabla SNCONT a través del campo CO_CONT de la tabla.
    /// </summary>
    public string CoCont { get; set; } = null!;

    /// <summary>
    /// Código del empleado a generarle la nómina, define el rango inicial de empleado
    /// </summary>
    public string? CodEmpD { get; set; }

    /// <summary>
    /// Código del empleado a generarle la nómina, define el rango final del grupo de empleados
    /// </summary>
    public string? CodEmpH { get; set; }

    /// <summary>
    /// Código del departamento a generarle la nómina, define el rango inicial del departamento
    /// </summary>
    public string? CoDepartD { get; set; }

    /// <summary>
    /// Código del departamento a generarle la nómina, define el rango final del departamento
    /// </summary>
    public string? CoDepartH { get; set; }

    /// <summary>
    /// Fecha de inicio de la nómina a generar
    /// </summary>
    public DateTime FecIni { get; set; }

    /// <summary>
    /// Fecha de finalización de la nómina a generar
    /// </summary>
    public DateTime FecFin { get; set; }

    /// <summary>
    /// Fecha de emisión de recibo, solo para contratos de tipo otros
    /// </summary>
    public DateTime FecEmis { get; set; }

    /// <summary>
    /// Indica si la nómina ha sido generada o esta cerrada 0- Ninguno, 1-Generada, 2-Cerrada
    /// </summary>
    public int Estado { get; set; }

    /// <summary>
    /// Código del contrato de la nómina a generar
    /// </summary>
    public int? CoCernomi { get; set; }

    /// <summary>
    /// Número consecutivo de cheques 1
    /// </summary>
    public int? Cheque1 { get; set; }

    /// <summary>
    /// Cantidad de cheques con el consecutivo 1
    /// </summary>
    public int? Cantcheq1 { get; set; }

    /// <summary>
    /// Número consecutivo de cheques 2
    /// </summary>
    public int? Cheque2 { get; set; }

    /// <summary>
    /// Cantidad de cheques con el consucutivo 2
    /// </summary>
    public int? Cantcheq2 { get; set; }

    /// <summary>
    /// Número consecutivo de cheques 3
    /// </summary>
    public int? Cheque3 { get; set; }

    /// <summary>
    /// Cantidad de cheques con el consucutivo 3
    /// </summary>
    public int? Cantcheq3 { get; set; }

    /// <summary>
    /// Número consecutivo de cheques 4
    /// </summary>
    public int? Cheque4 { get; set; }

    /// <summary>
    /// Cantidad de cheques con el consucutivo 4
    /// </summary>
    public int? Cantcheq4 { get; set; }

    /// <summary>
    /// Número consecutivo de cheques 5
    /// </summary>
    public int? Cheque5 { get; set; }

    /// <summary>
    /// Cantidad de cheques con el consucutivo 5
    /// </summary>
    public int? Cantcheq5 { get; set; }

    /// <summary>
    /// Número de transferencia bancaria
    /// </summary>
    public int? Transferencia { get; set; }

    /// <summary>
    /// Cantidad de transferencias bancarias
    /// </summary>
    public int? Canttransf { get; set; }

    /// <summary>
    /// Indica si el proceso a ejecutar se recuperara campos no fijos
    /// </summary>
    public string? SelEmple { get; set; }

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

    public virtual Sncernomi? CoCernomiNavigation { get; set; }

    public virtual Sncont CoContNavigation { get; set; } = null!;

    public virtual Sndepart? CoDepartDNavigation { get; set; }

    public virtual Sndepart? CoDepartHNavigation { get; set; }

    public virtual Snemple? CodEmpDNavigation { get; set; }

    public virtual Snemple? CodEmpHNavigation { get; set; }

    public virtual ICollection<Snrecibo> Snrecibo { get; set; } = new List<Snrecibo>();
}
