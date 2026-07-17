namespace MasterAdmin.Infrastructure.External.Models.ModelsNom;

public partial class Snintegr
{
    /// <summary>
    /// Número de la transferencia al sistema administrativo.
    /// </summary>
    public int InteNum { get; set; }

    /// <summary>
    /// Fecha de la transferencia. Fecha en que fue realizada la transferencia al sistema administrativo.
    /// </summary>
    public DateTime FecEmis { get; set; }

    /// <summary>
    /// Número de la orden de pago. Número de la primera orden de pago generada en el sistema administrativo al ser transferidos los recibos de pago.
    /// </summary>
    public int OrdeNum { get; set; }

    public string? OrdeNum2 { get; set; }

    /// <summary>
    /// Movimiento de banco. Número del primer movimiento de banco generado en el sistema administrativo al ser transferidos los recibos de pago.
    /// </summary>
    public int MovbNum { get; set; }

    public string? MovbNum2 { get; set; }

    /// <summary>
    /// Descripción de la transferencia al sistema administrativo.
    /// </summary>
    public string? DesInte { get; set; }

    /// <summary>
    /// Número de la primera Orden de Pago generada durante la transferencia.
    /// </summary>
    public int TipoTransf { get; set; }

    /// <summary>
    /// Código del contrato. Este campo se relaciona a la tabla SNCONT  a través del campo CO_CONT de la tabla.
    /// </summary>
    public string? CoCont { get; set; }

    /// <summary>
    /// Campo que determina si la transferencia se realizará agrupando los recibos de nómina por la información administrativa.
    /// </summary>
    public bool Agrupa { get; set; }

    /// <summary>
    /// Fecha de la nómina transferida al sistema administrativo.
    /// </summary>
    public DateTime? FecNomi { get; set; }

    /// <summary>
    /// Determina si la transferencia fue procesada o no.
    /// </summary>
    public bool Procesada { get; set; }

    /// <summary>
    /// Campo que determina el identificador del consecutivo - 01.
    /// </summary>
    public string? Conseid01 { get; set; }

    /// <summary>
    /// Campo que determina el número de identificadores del consecutivo - 01.
    /// </summary>
    public int Consenu01 { get; set; }

    /// <summary>
    /// Campo que determina el identificador del consecutivo - 02.
    /// </summary>
    public string? Conseid02 { get; set; }

    /// <summary>
    /// Campo que determina el número de identificadores del consecutivo - 02.
    /// </summary>
    public int Consenu02 { get; set; }

    /// <summary>
    /// Campo que determina el identificador del consecutivo - 03.
    /// </summary>
    public string? Conseid03 { get; set; }

    /// <summary>
    /// Campo que determina el número de identificadores del consecutivo - 03.
    /// </summary>
    public int Consenu03 { get; set; }

    /// <summary>
    /// Campo que determina el identificador del consecutivo - 04.
    /// </summary>
    public string? Conseid04 { get; set; }

    /// <summary>
    /// Campo que determina el número de identificadores del consecutivo - 04.
    /// </summary>
    public int Consenu04 { get; set; }

    /// <summary>
    /// Campo que determina el identificador del consecutivo - 05.
    /// </summary>
    public string? Conseid05 { get; set; }

    /// <summary>
    /// Campo que determina el número de identificadores del consecutivo - 05.
    /// </summary>
    public int Consenu05 { get; set; }

    /// <summary>
    /// Campo que determina el identificador del consecutivo - 06.
    /// </summary>
    public string? Conseid06 { get; set; }

    /// <summary>
    /// Campo que determina el número de identificadores del consecutivo - 06.
    /// </summary>
    public int Consenu06 { get; set; }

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
    /// Transferido. Identificador que el registro se encuentra transferido. (no se encuentra actualmente en uso)
    /// </summary>
    public string? Trasnfe { get; set; }

    /// <summary>
    /// Revisado. Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso)
    /// </summary>
    public string? Revisado { get; set; }

    /// <summary>
    /// Uso interno para manejo de concurrencia
    /// </summary>
    public byte[] Validador { get; set; } = null!;

    /// <summary>
    /// Código del Beneficio Social
    /// </summary>
    public int? CoBensocial { get; set; }

    public virtual Sngenbensocial? CoBensocialNavigation { get; set; }

    public virtual Sncont? CoContNavigation { get; set; }
}
