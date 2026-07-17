namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaParametroConc
{
    /// <summary>
    /// codigo de configuracion de la cuenta bancaria
    /// </summary>
    public string CoConf { get; set; } = null!;

    /// <summary>
    /// codigo del banco
    /// </summary>
    public string CoBan { get; set; } = null!;

    /// <summary>
    /// descripcion de la configuracion
    /// </summary>
    public string DesConf { get; set; } = null!;

    /// <summary>
    /// indica si la conciliacion bancaria automatica va a tomar en consideracion el numero del documento
    /// </summary>
    public bool OpcDoc { get; set; }

    /// <summary>
    /// Tipo de coincidencia
    /// </summary>
    public int ConcParcial { get; set; }

    /// <summary>
    /// cantidad de digitos a coincidir del codigo del movimiento
    /// </summary>
    public int CantidadDig { get; set; }

    /// <summary>
    /// Indica si la conciliacion bancaria automatica va a tomar en consideracion la fecha de los movimiento
    /// </summary>
    public bool OpcFec { get; set; }

    /// <summary>
    /// Indica el margen por debajo de la fecha del movimiento que se tomara en cuenta para la conciliacion
    /// </summary>
    public int MargenInf { get; set; }

    /// <summary>
    /// Indica el margen por encima de la fecha del movimiento que se tomara en cuenta para la conciliacion
    /// </summary>
    public int MargenSup { get; set; }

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

    public virtual SaBanco CoBanNavigation { get; set; } = null!;
}
