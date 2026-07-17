namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaDocumentoElectronico
{
    /// <summary>
    /// Código de documento electrónico
    /// </summary>
    public string CoDocElec { get; set; } = null!;

    /// <summary>
    /// Descripción de documento electrónico
    /// </summary>
    public string? DesDocElec { get; set; }

    /// <summary>
    /// Fecha de documento electrónico
    /// </summary>
    public DateTime FecDocElec { get; set; }

    /// <summary>
    /// Código de grupo de reporte
    /// </summary>
    public string CoGrupoRep { get; set; } = null!;

    /// <summary>
    /// Código de reporte
    /// </summary>
    public string CoReporte { get; set; } = null!;

    /// <summary>
    /// Nombre del stored procedure
    /// </summary>
    public string? SpDocElec { get; set; }

    /// <summary>
    /// Número }documento
    /// </summary>
    public string? DocNumDesde { get; set; }

    /// <summary>
    /// Número documento
    /// </summary>
    public string? DocNumHasta { get; set; }

    /// <summary>
    /// Fecha emisión documento
    /// </summary>
    public DateTime? FecEmisDesde { get; set; }

    /// <summary>
    /// Fecha emisión documento
    /// </summary>
    public DateTime? FecEmisHasta { get; set; }

    /// <summary>
    /// Fecha vencimiento documento
    /// </summary>
    public DateTime? FecVencDesde { get; set; }

    /// <summary>
    /// Fecha vencimiento documento
    /// </summary>
    public DateTime? FecVencHasta { get; set; }

    /// <summary>
    /// Código cliente
    /// </summary>
    public string? CoCliDesde { get; set; }

    /// <summary>
    /// Código cliente
    /// </summary>
    public string? CoCliHasta { get; set; }

    /// <summary>
    /// Código proveedor
    /// </summary>
    public string? CoProvDesde { get; set; }

    /// <summary>
    /// Código proveedor
    /// </summary>
    public string? CoProvHasta { get; set; }

    /// <summary>
    /// Estatus del documento
    /// </summary>
    public string? Status { get; set; }

    /// <summary>
    /// Formato de envio del documento
    /// </summary>
    public int? TipoDocSalida { get; set; }

    /// <summary>
    /// Enviar Correo
    /// </summary>
    public bool Enviarcorreo { get; set; }

    /// <summary>
    /// Mantener archivos
    /// </summary>
    public bool Mantenerarchivos { get; set; }

    /// <summary>
    /// Ubicación del archivo
    /// </summary>
    public string? RutaArch { get; set; }

    /// <summary>
    /// Asunto del correo
    /// </summary>
    public string? CorreoAsunto { get; set; }

    /// <summary>
    /// Enviar correo con copia
    /// </summary>
    public string? CorreoCc { get; set; }

    /// <summary>
    /// Enviar correo con copia oculta
    /// </summary>
    public string? CorreoBcc { get; set; }

    /// <summary>
    /// Cuerpo del correo
    /// </summary>
    public string? CorreoCuerpo { get; set; }

    /// <summary>
    /// Firma del correo
    /// </summary>
    public string? CorreoFirma { get; set; }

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
    /// Reservado por el sistemaReservado por el sistema
    /// </summary>
    public string? Trasnfe { get; set; }

    /// <summary>
    /// Marca de tiempo usada en el control de concurrencia
    /// </summary>
    public byte[] Validador { get; set; } = null!;

    /// <summary>
    /// Identificador Unico
    /// </summary>
    public Guid? Rowguid { get; set; }

    /// <summary>
    /// Procesado
    /// </summary>
    public bool Procesado { get; set; }

    /// <summary>
    /// Log
    /// </summary>
    public string? Log { get; set; }

    /// <summary>
    /// Tipo de documento
    /// </summary>
    public string TipoDocumento { get; set; } = null!;

    public virtual SaCliente? CoCliDesdeNavigation { get; set; }

    public virtual SaCliente? CoCliHastaNavigation { get; set; }

    public virtual SaProveedor? CoProvDesdeNavigation { get; set; }

    public virtual SaProveedor? CoProvHastaNavigation { get; set; }
}
