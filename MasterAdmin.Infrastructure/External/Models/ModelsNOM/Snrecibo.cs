namespace MasterAdmin.Infrastructure.External.Models.ModelsNom;

public partial class Snrecibo
{
    /// <summary>
    /// Número del recibo de pago.
    /// </summary>
    public int ReciNum { get; set; }

    /// <summary>
    /// Código de la generación asociada
    /// </summary>
    public int? CoGennomi { get; set; }

    /// <summary>
    /// Código del contrato.   Este campo se relaciona a la tabla SNCONT  a través del campo CO_CONT de la tabla.
    /// </summary>
    public string CoCont { get; set; } = null!;

    /// <summary>
    /// Código del trabajador. Este campo se relaciona a la tabla SNEMPLE  a través del campo COD_EMP de la tabla.
    /// </summary>
    public string CodEmp { get; set; } = null!;

    /// <summary>
    /// Fecha de inicio del recibo de pago. Identificará adicionalmente la fecha inicial de la nómina generada para el recibo de pago.
    /// </summary>
    public DateTime FecInic { get; set; }

    /// <summary>
    /// Fecha de emisión del recibo de pago. Identificará adicionalmente la fecha final de la nómina generada para el recibo de pago.
    /// </summary>
    public DateTime FecEmis { get; set; }

    /// <summary>
    /// Información contable. En este campo se almacenará la información contable del registro: cuenta contable, cuenta de gastos y distribución de los centros de costos.
    /// </summary>
    public string? DisCen { get; set; }

    /// <summary>
    /// Número de la Transferencia. Identifica el número de transferencia al administrativo en la cual fue procesado el recibo de pago
    /// </summary>
    public int InteNum { get; set; }

    /// <summary>
    /// Número de Orden de Pago o Movimiento de Banco. Identificará el número generado en el sistema administrativo cuando fue transferido el recibo de pago.
    /// </summary>
    public int OrdeNum { get; set; }

    public string? OrdeNum2 { get; set; }

    /// <summary>
    /// Código del beneficiario. Este campo forma parte de la información administrativa del registro.
    /// </summary>
    public string? CodBen { get; set; }

    /// <summary>
    /// Código de la cuenta de ingreso. Este campo forma parte de la información administrativa del registro.
    /// </summary>
    public string? CoIngr { get; set; }

    /// <summary>
    /// Código de la cuenta bancaria. Este campo forma parte de la información administrativa del registro.
    /// </summary>
    public string? CodCta { get; set; }

    /// <summary>
    /// Código de la caja. Este campo forma parte de la información administrativa del registro.
    /// </summary>
    public string? CodCaja { get; set; }

    /// <summary>
    /// Código de departamento.
    /// </summary>
    public string CoDepart { get; set; } = null!;

    /// <summary>
    /// Código de la forma de pago. Este campo forma parte de la información administrativa del registro.
    /// </summary>
    public string? FormaPag { get; set; }

    /// <summary>
    /// Número de cheque. Identifica el número que se le colocará en la orden de pago al ser transferido el recibo de pago al sistema administrativo.
    /// </summary>
    public string? CheqNum { get; set; }

    /// <summary>
    /// Fecha del comprobante. Fecha del comprobante generado en la integración contable del recibo.
    /// </summary>
    public DateTime? Feccom { get; set; }

    /// <summary>
    /// Número del comprobante. Número del comprobante generado en la integración contable del recibo.
    /// </summary>
    public int Numcom { get; set; }

    /// <summary>
    /// Código de la sucursal. Este campo forma parte de la información administrativa del registro.
    /// </summary>
    public string? CodSuc { get; set; }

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
    /// Campo calculado (uso interno)
    /// </summary>
    public int? Fechaunica { get; set; }

    public virtual Sncont CoContNavigation { get; set; } = null!;

    public virtual Sndepart CoDepartNavigation { get; set; } = null!;

    public virtual Sngennomi? CoGennomiNavigation { get; set; }

    public virtual Snemple CodEmpNavigation { get; set; } = null!;

    public virtual ICollection<Snnomi> Snnomi { get; set; } = new List<Snnomi>();
}
