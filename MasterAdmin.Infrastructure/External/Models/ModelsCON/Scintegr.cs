namespace MasterAdmin.Infrastructure.External.Models.ModelsCon;

public partial class Scintegr
{
    /// <summary>
    /// Número de integración.
    /// </summary>
    public int InteNum { get; set; }

    /// <summary>
    /// Fecha de emisión de la integración.
    /// </summary>
    public DateTime? FecEmis { get; set; }

    /// <summary>
    /// Fecha  de inicio de la integración.
    /// </summary>
    public DateTime Desde { get; set; }

    /// <summary>
    /// Fecha final de la integración.
    /// </summary>
    public DateTime Hasta { get; set; }

    /// <summary>
    /// Fecha del comprobante.
    /// </summary>
    public DateTime? Feccom { get; set; }

    /// <summary>
    /// Número de comprobante.Número de comprobante generado por la integración con administrativo.
    /// </summary>
    public int? Numcom { get; set; }

    /// <summary>
    /// Descripción de la integración.
    /// </summary>
    public string? DesInte { get; set; }

    /// <summary>
    /// Documentos no integrados. Identificador de que se realizará la integración en aquellos documentos no  integrados con anterioridad.
    /// </summary>
    public bool Docnoint { get; set; }

    /// <summary>
    /// Marcar. Identificador que los documentos se marcarán como contabilizados.
    /// </summary>
    public bool Marcar { get; set; }

    /// <summary>
    /// Validar cuadrado. Identificador de que se validará si el comprobante se encuentra cuadrado o no.
    /// </summary>
    public bool ValCuad { get; set; }

    /// <summary>
    /// Comprobante por fecha. Identificador de que el comprobante de integración se generará  por fecha.
    /// </summary>
    public bool Compxfec { get; set; }

    /// <summary>
    /// Comprobante por tipo. Identificador de que el comprobante de integración se generará por tipo de documento.
    /// </summary>
    public bool Compxtip { get; set; }

    /// <summary>
    /// Criterio de Costeo. Identificador de que el criterio que se va ha utilizar en la contabilización es por: 1(costo promedio) o  2(último costo).
    /// </summary>
    public int Criterio { get; set; }

    /// <summary>
    /// Agrupamiento.Identificador de que la contabilización se agrupará por: 1(ninguno),2(inventario),3(trabajador), 4(inventario y trabajador) o 5(global).
    /// </summary>
    public int Agrupam { get; set; }

    /// <summary>
    /// Compras. Identificador de que se procesarán los documentos de compras .
    /// </summary>
    public bool Compras { get; set; }

    /// <summary>
    /// Pagos. Identificador de que se procesarán los documentos de pagos .
    /// </summary>
    public bool Pagos { get; set; }

    /// <summary>
    /// Devoluciones de proveedores.Identificador de que se procesarán los documentos de las devoluciones de proveedores. .
    /// </summary>
    public bool DevPro { get; set; }

    /// <summary>
    /// Nota de credito de proveedores.Identificador de que se procesarán los documentos de  las notas de creditos de proveedores .
    /// </summary>
    public bool NcrPro { get; set; }

    /// <summary>
    /// Nota de debito de proveedores. Identificador de que se procesarán los documentos de las notas de debito de proveedores. 
    /// </summary>
    public bool NdbPro { get; set; }

    /// <summary>
    /// Giros de proveedores.Identificador de que se procesarán los documentos de los giros de los proveedores.
    /// </summary>
    public bool GirPro { get; set; }

    /// <summary>
    /// Cheques devueltos de proveedores. Identificador de que se procesarán los documentos de los cheques devueltos de proveedores.
    /// </summary>
    public bool ChdevPro { get; set; }

    /// <summary>
    /// Adelantos del proveedor.No se encuentra actualmente en uso ,se procesan como cobros.
    /// </summary>
    public bool AdelPro { get; set; }

    /// <summary>
    /// ISLR del proveedor.No se encuentra actualmente en uso, se encuentra unido a N_DB(nota de debito).
    /// </summary>
    public bool IslrPro { get; set; }

    /// <summary>
    /// Ventas.Identificador de que se procesarán los documentos de ventas.
    /// </summary>
    public bool Ventas { get; set; }

    /// <summary>
    /// Cobros.Identificador de que se procesarán los documentos de cobros .
    /// </summary>
    public bool Cobros { get; set; }

    /// <summary>
    /// Devolución de clientes.Identificador de que se procesarán los documentos de las devoluciones de clientes.
    /// </summary>
    public bool DevCli { get; set; }

    /// <summary>
    /// Notas de crédito del cliente. Identificador de que se procesarán los documentos de las notas de crédito del cliente .
    /// </summary>
    public bool NcrCli { get; set; }

    /// <summary>
    /// Notas de debito del cliente. Identificador de que se procesarán los documentos de las notas de debito del cliente .
    /// </summary>
    public bool NdbCli { get; set; }

    /// <summary>
    /// Giros del cliente. Identificador de que se procesarán los documentos de los giros del  clientes.
    /// </summary>
    public bool GirCli { get; set; }

    /// <summary>
    /// Cheques devueltos del cliente. Identificador de que se procesarán los documentos de los cheques devueltos del cliente .
    /// </summary>
    public bool ChdevCli { get; set; }

    /// <summary>
    /// Adelantos del cliente.No se encuentran actualmente en uso , se procesan como cobros.
    /// </summary>
    public bool AdelCli { get; set; }

    /// <summary>
    /// ISLR del cliente.No se encuentra actualmente en uso, se encuentra unido a la N_DB(nota de debito).
    /// </summary>
    public bool IslrCli { get; set; }

    /// <summary>
    /// Orden de pago. Identificador de que se procesarán los comprobantes de las ordenes de pago .
    /// </summary>
    public bool OrdPago { get; set; }

    /// <summary>
    /// Movimientos de caja. Identificador de que se procesarán los documentos de los movimientos de caja .
    /// </summary>
    public bool MovCaja { get; set; }

    /// <summary>
    /// Movimientos de banco.Identificador de que se procesarán los documentos de los movimientos de banco .
    /// </summary>
    public bool MovBanco { get; set; }

    /// <summary>
    /// Ajustes. Identificador de que se procesarán los documentos de ajuste.
    /// </summary>
    public bool Ajustes { get; set; }

    /// <summary>
    /// Notas de entrega.Identificador de que se procesarán los documentos de las notas de entrega.
    /// </summary>
    public bool NotEnt { get; set; }

    /// <summary>
    /// Compuestos Generados. Identificador de que procesarán los documentos de  compuestos generados.
    /// </summary>
    public bool ComGen { get; set; }

    /// <summary>
    /// Nomina.Identificador de que se procesarán los  documentos generados por la nomina.
    /// </summary>
    public bool Nomina { get; set; }

    /// <summary>
    /// Notas de recepción.Identificador de que se procesarán los documentos de notas de recepción .
    /// </summary>
    public bool NotRec { get; set; }

    /// <summary>
    /// Todos.Identificador de que se procesarán todos los tipos de documentos.
    /// </summary>
    public bool Todos { get; set; }

    /// <summary>
    /// Actualizar última fecha de integración.Identificador de que se actualizará la fecha de la última integración .
    /// </summary>
    public bool ActUltf { get; set; }

    /// <summary>
    /// Plantillas de Compras Identificador de que se proserán los documentos de plantillas de compras
    /// </summary>
    public bool Placom { get; set; }

    /// <summary>
    /// Plantillas de Venta Identificador de que se proserán los documentos de plantillas de ventas
    /// </summary>
    public bool Plavent { get; set; }

    /// <summary>
    /// Doc. de ajustes proveedores Identificador de que se proserán los documentos de Doc. de ajustes prov.
    /// </summary>
    public bool Ajupr { get; set; }

    /// <summary>
    /// Doc. de ajustes clientes Identificador de que se proserán los documentos de Doc. de ajustes clientes
    /// </summary>
    public bool Ajucl { get; set; }

    /// <summary>
    /// Traslados entre almacenes Identificador de que se proserán los documentos de traslados entre almacen
    /// </summary>
    public bool TrasAlm { get; set; }

    /// <summary>
    /// Pedidos Identificador de que se proserán los documentos de pedidos
    /// </summary>
    public bool Pedidos { get; set; }

    /// <summary>
    /// Ordenes de compra Identificador de que se proserán los documentos de Ordenes de compra
    /// </summary>
    public bool Ordenes { get; set; }

    /// <summary>
    /// valor de la sucursal. Por defecto “Todos” y guarda null en el campo
    /// </summary>
    public string? CoSucuDesde { get; set; }

    public string? CoSucuHasta { get; set; }

    /// <summary>
    /// Valor del contrato. Por defecto “Todos” y guarda null en el campo.
    /// </summary>
    public string? CoContDesde { get; set; }

    public string? CoContHasta { get; set; }

    /// <summary>
    /// Generar renglón de ajuste por diferencia. Valores: Si/No 
    /// </summary>
    public bool Ajustexdif { get; set; }

    /// <summary>
    /// Ordenar por Tipo - Doc Ref. - Fecha /  Fecha – Tipo – Doc Ref. Valores: 0 Tipo - Doc Ref. - Fecha 1 Fecha – Tipo – Doc
    /// </summary>
    public int Orden { get; set; }

    /// <summary>
    /// Contabilizar Nomina con auxiliar “O” (Beneficiario). Valores: Si/No
    /// </summary>
    public bool AuxiliarNom { get; set; }

    /// <summary>
    /// Procesado. Identificador de que el registro esta procesado.(no se encuentra actualmente en uso).
    /// </summary>
    public int Procesado { get; set; }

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
    /// Fecha de la última modificación.
    /// </summary>
    public DateTime FeUsMo { get; set; }

    /// <summary>
    /// Campo adicional 1.Campo adicional 1 , el cual es mostrado en la carpeta de adicionales de la pantalla.
    /// </summary>
    public string? Campo1 { get; set; }

    /// <summary>
    /// Campo adicional 2.Campo adicional 2 , el cual es mostrado en la carpeta de adicionales de la pantalla.
    /// </summary>
    public string? Campo2 { get; set; }

    /// <summary>
    /// Campo adicional 3.Campo adicional 3 , el cual es mostrado en la carpeta de adicionales de la pantalla.
    /// </summary>
    public string? Campo3 { get; set; }

    /// <summary>
    /// Campo adicional 4.Campo adicional 4 , el cual es mostrado en la carpeta de adicionales de la pantalla.
    /// </summary>
    public string? Campo4 { get; set; }

    /// <summary>
    /// Campo adicional 5.Campo adicional 5 , el cual es mostrado en la carpeta de adicionales de la pantalla.
    /// </summary>
    public string? Campo5 { get; set; }

    /// <summary>
    /// Campo adicional 6.Campo adicional 6 , el cual es mostrado en la carpeta de adicionales de la pantalla.
    /// </summary>
    public string? Campo6 { get; set; }

    /// <summary>
    /// Campo adicional 7.Campo adicional 7 , el cual es mostrado en la carpeta de adicionales de la pantalla.
    /// </summary>
    public string? Campo7 { get; set; }

    /// <summary>
    /// Campo adicional 8.Campo adicional 8 , el cual es mostrado en la carpeta de adicionales de la pantalla.
    /// </summary>
    public string? Campo8 { get; set; }

    /// <summary>
    /// Transferido.Identificador de que el registro se encuentra transferido.(no se encuentra actualmente en uso).
    /// </summary>
    public string? Trasnfe { get; set; }

    /// <summary>
    /// Revisado.Identificador de que el registro se encuentra revisado. (no se encuentra actualmente en uso).
    /// </summary>
    public string? Revisado { get; set; }

    /// <summary>
    /// Uso interno para manejo de concurrencia
    /// </summary>
    public byte[] Validador { get; set; } = null!;
}
