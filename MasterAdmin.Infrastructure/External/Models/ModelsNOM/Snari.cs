namespace MasterAdmin.Infrastructure.External.Models.ModelsNom;

public partial class Snari
{
    /// <summary>
    /// Fecha de registro
    /// </summary>
    public DateTime Fecha { get; set; }

    /// <summary>
    /// Código del trabajador.
    /// </summary>
    public string CodEmp { get; set; } = null!;

    /// <summary>
    /// Variacion del ARI. 1: Primera Declaracion del Ejercicio, 2: marzo, 3:junio,  4:Septiembre , 5:Diciembre
    /// </summary>
    public int Variacion { get; set; }

    /// <summary>
    /// Establece el año que va a ser cargado en el calendario
    /// </summary>
    public int? Anho { get; set; }

    /// <summary>
    /// Descripción de la planilla ARI
    /// </summary>
    public string Descripcion { get; set; } = null!;

    /// <summary>
    /// Nombre de la Empresa A
    /// </summary>
    public string? EmpresaA { get; set; }

    /// <summary>
    /// Nombre de la Empresa B
    /// </summary>
    public string? EmpresaB { get; set; }

    /// <summary>
    /// Nombre de la Empresa C
    /// </summary>
    public string? EmpresaC { get; set; }

    /// <summary>
    /// Nombre de la Empresa D
    /// </summary>
    public string? EmpresaD { get; set; }

    /// <summary>
    /// Anho gravable de la planilla AR-I
    /// </summary>
    public int AnhoGravable { get; set; }

    /// <summary>
    /// Cantidad de la Empresa A
    /// </summary>
    public decimal? CantEmpresaA { get; set; }

    /// <summary>
    /// Cantidad de la Empresa B
    /// </summary>
    public decimal? CantEmpresaB { get; set; }

    /// <summary>
    /// Cantidad de la Empresa C
    /// </summary>
    public decimal? CantEmpresaC { get; set; }

    /// <summary>
    /// Cantidad de la Empresa D
    /// </summary>
    public decimal? CantEmpresaD { get; set; }

    /// <summary>
    /// Total que estima percibir (Cant_empresa_a+Cant_empresa_b+Cant_empresa_c+Cant_empresa_d)
    /// </summary>
    public decimal? TotalA { get; set; }

    /// <summary>
    /// Conversión de las Remuneraciones Estimadas en A a Unidades Tributarias (U.T.)
    /// </summary>
    public decimal? TotalB { get; set; }

    /// <summary>
    /// Institutos docentes por la educación del contribuyente y descendientes no mayores de 25 años
    /// </summary>
    public decimal? InstDocentes { get; set; }

    /// <summary>
    /// Primas de seguros de hospitalización, cirugía y maternidad. 
    /// </summary>
    public decimal? PrimariasSegHcm { get; set; }

    /// <summary>
    /// Servicios médicos odontológicos y de hospitalización  (incluye carga familiar).
    /// </summary>
    public decimal? ServiciosMoh { get; set; }

    /// <summary>
    /// Intereses para la adquisición de la vivienda principal o de lo pagado por alquiler de la vivienda que le sirve de asiento permanente del hogar
    /// </summary>
    public decimal? InteresesVivienda { get; set; }

    /// <summary>
    /// Suma de los 4 montos previos
    /// </summary>
    public decimal? TotalC { get; set; }

    /// <summary>
    /// Conversión de los Desgravamenes Estimados en C a Unidades Tributarias (U.T.)
    /// </summary>
    public decimal? TotalD { get; set; }

    /// <summary>
    /// Desgravamen Único
    /// </summary>
    public decimal? TotalE { get; set; }

    /// <summary>
    /// Remuneraciones Determinadas en B menos Desgravamenes Determinados en C
    /// </summary>
    public decimal? TotalF { get; set; }

    /// <summary>
    /// Cálculo de Impuesto Estimado para el año gravable
    /// </summary>
    public decimal? TotalG { get; set; }

    /// <summary>
    /// Rebaja persona natural
    /// </summary>
    public decimal? RebPersoNatural { get; set; }

    /// <summary>
    /// Cantidad de personas como carga familiar
    /// </summary>
    public int? CantCargaFami { get; set; }

    /// <summary>
    /// Valor de Carga Familiar
    /// </summary>
    public decimal? CargaFamiliar { get; set; }

    /// <summary>
    /// Bolivares en impuestos retenidos en anhos anteriores
    /// </summary>
    public decimal? BsImpuestosReten { get; set; }

    /// <summary>
    /// Valor de la Unidad Tributaria
    /// </summary>
    public decimal? UnidadTributaria { get; set; }

    /// <summary>
    /// Impuestos retenidos de más en años anteriores
    /// </summary>
    public decimal? ImpRetenAnhosAnter { get; set; }

    /// <summary>
    /// Total de rebajas de impuesto
    /// </summary>
    public decimal? TotalH { get; set; }

    /// <summary>
    /// Impuesto estimado retenido anhos gravable
    /// </summary>
    public decimal? TotalI { get; set; }

    /// <summary>
    /// Porcentaje de retención inicial
    /// </summary>
    public decimal? TotalJ { get; set; }

    /// <summary>
    /// Total impuesto hasta la fecha
    /// </summary>
    public decimal? TotalImpHasta { get; set; }

    /// <summary>
    /// Total remuneraciones hasta la fecha
    /// </summary>
    public decimal? TotalRemunHasta { get; set; }

    /// <summary>
    /// Total remuneraciones hasta la fecha
    /// </summary>
    public decimal? TotalK { get; set; }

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
}
