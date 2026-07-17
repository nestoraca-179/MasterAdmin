namespace MasterAdmin.Infrastructure.External.Models.ModelsNom;

public partial class Snpresta
{
    /// <summary>
    /// Número del préstamo.
    /// </summary>
    public int CoPresta { get; set; }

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
    /// Monto del préstamo.
    /// </summary>
    public decimal Monto { get; set; }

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
    /// Monto especial de la cuota. Monto especial a cancelar por la cuota del préstamo en la nómina a generar.
    /// </summary>
    public decimal Cuotaesp { get; set; }

    /// <summary>
    /// Monto de interés.
    /// </summary>
    public decimal Montointeres { get; set; }

    /// <summary>
    /// Monto total abonado en el préstamo. Este monto incluye las cuotas canceladas por la nómina y las cuotas adicionales abonadas al saldo.
    /// </summary>
    public decimal Abonado { get; set; }

    /// <summary>
    /// Tipo de Préstamo. Identifica si el  préstamo es de tipo: 1: estudio, 2: compra de vivienda, 3: personal, 4: remodelacion de vivienda, 5: otro 1, 6: otro 2 o 7: otro 3.
    /// </summary>
    public int Tipo { get; set; }

    /// <summary>
    /// Status del préstamo. Identificador si el préstamo se encuentra suspendido o no. Cuando este campo se encuentre marcado el préstamo no será tomado en cuenta en el momento de la generación de la nómina.
    /// </summary>
    public bool Status { get; set; }

    /// <summary>
    /// Comentario del préstamo.
    /// </summary>
    public string? Comentario { get; set; }

    /// <summary>
    /// Monto  1.  Monto adicionalmente abonado al saldo del préstamo.
    /// </summary>
    public decimal? Abono1 { get; set; }

    /// <summary>
    /// Fecha  1.  Fecha en que fué hecho el abono adicional al saldo del préstamo.
    /// </summary>
    public DateTime? Fecha1 { get; set; }

    /// <summary>
    /// Monto  2.  Monto adicionalmente abonado al saldo del préstamo.
    /// </summary>
    public decimal? Abono2 { get; set; }

    /// <summary>
    /// Fecha  2.  Fecha en que fué hecho el abono adicional al saldo del préstamo.
    /// </summary>
    public DateTime? Fecha2 { get; set; }

    /// <summary>
    /// Monto  3.  Monto adicionalmente abonado al saldo del préstamo.
    /// </summary>
    public decimal? Abono3 { get; set; }

    /// <summary>
    /// Fecha  3.  Fecha en que fué hecho el abono adicional al saldo del préstamo.
    /// </summary>
    public DateTime? Fecha3 { get; set; }

    /// <summary>
    /// Monto  4.  Monto adicionalmente abonado al saldo del préstamo.
    /// </summary>
    public decimal? Abono4 { get; set; }

    /// <summary>
    /// Fecha  4.  Fecha en que fué hecho el abono adicional al saldo del préstamo.
    /// </summary>
    public DateTime? Fecha4 { get; set; }

    /// <summary>
    /// Monto  5.  Monto adicionalmente abonado al saldo del préstamo.
    /// </summary>
    public decimal? Abono5 { get; set; }

    /// <summary>
    /// Fecha  5.  Fecha en que fué hecho el abono adicional al saldo del préstamo.
    /// </summary>
    public DateTime? Fecha5 { get; set; }

    /// <summary>
    /// Tipo de interés. Identificará si el cálculo del interés del préstamo será sobre: 1: el monto, 2:  sobre el saldo.
    /// </summary>
    public int TipInte { get; set; }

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

    public virtual Snemple CodEmpNavigation { get; set; } = null!;

    public virtual ICollection<Snnomi> Snnomi { get; set; } = new List<Snnomi>();
}
