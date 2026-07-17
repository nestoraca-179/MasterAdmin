namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaFacturaCompraImportacion
{
    /// <summary>
    /// Número de Documento
    /// </summary>
    public string DocNum { get; set; } = null!;

    /// <summary>
    /// Tipo de Documento &quot;FACT&quot; o &quot;PLAN&quot;
    /// </summary>
    public string CoTipoDoc { get; set; } = null!;

    /// <summary>
    /// Número de Planilla de Importación
    /// </summary>
    public string? NumPlanImpor { get; set; }

    /// <summary>
    /// Número de Expediente de Importación
    /// </summary>
    public string? NumExpImpor { get; set; }

    /// <summary>
    /// Código del Incoterm
    /// </summary>
    public string? CoIncoterm { get; set; }

    /// <summary>
    /// Lugar de Embarque
    /// </summary>
    public string? LugarEmbarque { get; set; }

    /// <summary>
    /// Lugar de Desembarque
    /// </summary>
    public string? LugarDesembarque { get; set; }

    /// <summary>
    /// Empresa de transporte
    /// </summary>
    public string? EmpresaTransporte { get; set; }

    /// <summary>
    /// Documentación
    /// </summary>
    public string? Documentacion { get; set; }

    /// <summary>
    /// Condiciones del seguro
    /// </summary>
    public string? CondicionesSeguro { get; set; }

    /// <summary>
    /// Empaque
    /// </summary>
    public string? Empaque { get; set; }

    /// <summary>
    /// Marcas
    /// </summary>
    public string? Marcas { get; set; }

    /// <summary>
    /// Campo Adicional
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
    /// Codigo del usuario que ingreso el registro
    /// </summary>
    public string CoUsIn { get; set; } = null!;

    /// <summary>
    /// Codigo de la sucursal donde fue ingresado el registro
    /// </summary>
    public string? CoSucuIn { get; set; }

    /// <summary>
    /// Fecha de insercion del registro
    /// </summary>
    public DateTime FeUsIn { get; set; }

    /// <summary>
    /// Codigo del usuario que hizo la ultima modificación en el registro
    /// </summary>
    public string CoUsMo { get; set; } = null!;

    /// <summary>
    /// Codigo de la sucursal donde fue modificado por ultima vez el registro
    /// </summary>
    public string? CoSucuMo { get; set; }

    /// <summary>
    /// Fecha de la ultima modificacion del registro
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
    /// Marca de tiempo usada en el control de concurrencia
    /// </summary>
    public byte[] Validador { get; set; } = null!;

    /// <summary>
    /// Identificador Unico
    /// </summary>
    public Guid Rowguid { get; set; }

    public virtual SaIncoterm? CoIncotermNavigation { get; set; }
}
