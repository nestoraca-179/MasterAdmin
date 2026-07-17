namespace MasterAdmin.Infrastructure.External.Models.ModelsNom;

public partial class Snbensocial
{
    /// <summary>
    /// Código del Beneficio Social
    /// </summary>
    public string CoBensocial { get; set; } = null!;

    /// <summary>
    /// Descripcion del Beneficio Social
    /// </summary>
    public string DesBensocial { get; set; } = null!;

    /// <summary>
    /// Código del trabajador. Este campo se relaciona a la tabla SNEMPLE  a través del campo COD_EMP de la tabla.
    /// </summary>
    public string CodEmp { get; set; } = null!;

    /// <summary>
    /// Indica si el beneficio social esta inactivo
    /// </summary>
    public bool Inactivo { get; set; }

    /// <summary>
    /// Fecha de emision del Beneficio Social
    /// </summary>
    public DateTime Fechaemision { get; set; }

    /// <summary>
    /// Codigo del Tipo de beneficio social
    /// </summary>
    public string CoTipobensoc { get; set; } = null!;

    /// <summary>
    /// Codigo del Grupo familiar
    /// </summary>
    public string? CoGruFa { get; set; }

    /// <summary>
    /// Codigo de la Empresa de servicio
    /// </summary>
    public string? CoEmpserv { get; set; }

    /// <summary>
    /// Comentario del Beneficio Social
    /// </summary>
    public string? Comentario { get; set; }

    /// <summary>
    /// Monto total del Beneficio Social
    /// </summary>
    public decimal Montototal { get; set; }

    /// <summary>
    /// Porcentaje a cancelar del Beneficio Social
    /// </summary>
    public decimal Porcentajeacancelar { get; set; }

    /// <summary>
    /// Monto a cancelar del Beneficio Social
    /// </summary>
    public decimal Montoacancelar { get; set; }

    /// <summary>
    /// Frecuencia de pago: Semanal(1), Quincenal(2), Mensual(3)
    /// </summary>
    public int? Frecuencia { get; set; }

    /// <summary>
    /// Fecha del proximo pago
    /// </summary>
    public DateTime? Proximopago { get; set; }

    /// <summary>
    /// Código del Beneficiario
    /// </summary>
    public string? CodBen { get; set; }

    /// <summary>
    /// Código de la Cuenta de Ingreso del Contrato
    /// </summary>
    public string? CoIngr { get; set; }

    /// <summary>
    /// Código de la cuenta bancaria
    /// </summary>
    public string? CodCta { get; set; }

    /// <summary>
    /// Código de caja
    /// </summary>
    public string? CodCaja { get; set; }

    /// <summary>
    /// Forma de pago
    /// </summary>
    public string? FormaPag { get; set; }

    /// <summary>
    /// Número de cheque
    /// </summary>
    public string? CheqNum { get; set; }

    /// <summary>
    /// Código de la sucursal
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
    public string? CoUsMo { get; set; }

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

    public virtual Snempserv? CoEmpservNavigation { get; set; }

    public virtual Sntipobensoc CoTipobensocNavigation { get; set; } = null!;

    public virtual Snemple CodEmpNavigation { get; set; } = null!;

    public virtual ICollection<SnrenGenbensocial> SnrenGenbensocial { get; set; } = new List<SnrenGenbensocial>();
}
