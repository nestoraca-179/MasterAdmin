namespace MasterAdmin.Infrastructure.External.Models.ModelsNom;

public partial class Snpresdet
{
    /// <summary>
    /// Número del préstamo.
    /// </summary>
    public int CoPresdet { get; set; }

    /// <summary>
    /// Fecha a partir de la cual será deducido el préstamo al trabajador. (Fecha de la primera cuota)
    /// </summary>
    public DateTime Fecha { get; set; }

    /// <summary>
    /// Código del trabajador. Este campo se relaciona a la tabla SNEMPLE a través del campo COD_EMP de la tabla.
    /// </summary>
    public string CodEmp { get; set; } = null!;

    /// <summary>
    /// Fecha de asignación del préstamo.
    /// </summary>
    public DateTime FechaPres { get; set; }

    /// <summary>
    /// Indica si el préstamo fue asignado por nómina
    /// </summary>
    public bool Asignanomi { get; set; }

    /// <summary>
    /// Monto del préstamo.
    /// </summary>
    public decimal Monto { get; set; }

    /// <summary>
    /// Indica la frecuencia de pago del prestamo, Semanal (1), Quincenal (2), Mensual (3)
    /// </summary>
    public int Frecuencia { get; set; }

    /// <summary>
    /// Porcentaje de interés. Servirá para calcular el interés a cancelar sobre el préstamo.
    /// </summary>
    public decimal Interes { get; set; }

    /// <summary>
    /// Cantidad de cuotas del préstamo. Será una cantidad aproximada de cuotas en las cuales será cancelado el préstamo.
    /// </summary>
    public int Cuotas { get; set; }

    /// <summary>
    /// Número de cuotas canceladas del préstamo.
    /// </summary>
    public int Canceladas { get; set; }

    /// <summary>
    /// Monto de las cuotas a cancelar del préstamo.
    /// </summary>
    public decimal Montocuota { get; set; }

    /// <summary>
    /// Monto de interés.
    /// </summary>
    public decimal Montointeres { get; set; }

    /// <summary>
    /// Monto total abonado en el préstamo. Este monto incluye las cuotas canceladas por la nómina y las cuotas adicionales abonadas al saldo.
    /// </summary>
    public decimal Abonado { get; set; }

    /// <summary>
    /// Monto de los intereses pagados
    /// </summary>
    public decimal Interespag { get; set; }

    /// <summary>
    /// Monto del saldo del préstamo
    /// </summary>
    public decimal Saldo { get; set; }

    /// <summary>
    /// Tipo de Préstamo. Este campo se relaciona a la tabla SNTIPOPREST a través del campo CO_TIPOPREST de la tabla.
    /// </summary>
    public string CoTipoprest { get; set; } = null!;

    /// <summary>
    /// Status del préstamo. Identificador si el préstamo se encuentra suspendido o no. Cuando este campo se encuentre marcado el préstamo no será tomado en cuenta en el momento de la generación de la nómina.
    /// </summary>
    public bool Status { get; set; }

    /// <summary>
    /// Suspendido hasta la fecha
    /// </summary>
    public DateTime? Suspenfecha { get; set; }

    /// <summary>
    /// Comentario del préstamo.
    /// </summary>
    public string? Comentario { get; set; }

    /// <summary>
    /// Tipo de interés. Identificará si el cálculo del interés del préstamo en base al metodo: 1=Frances ,2=Americano Simple
    /// </summary>
    public int TipInte { get; set; }

    /// <summary>
    /// Monto neto del préstamo.
    /// </summary>
    public decimal Neto { get; set; }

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
    /// Uso interno para manejo de concurrencia.
    /// </summary>
    public byte[] Validador { get; set; } = null!;

    public Guid Rowguid { get; set; }

    public virtual Sntipoprest CoTipoprestNavigation { get; set; } = null!;

    public virtual Snemple CodEmpNavigation { get; set; } = null!;

    public virtual ICollection<Snnomi> Snnomi { get; set; } = new List<Snnomi>();

    public virtual ICollection<SnrenPd> SnrenPd { get; set; } = new List<SnrenPd>();
}
