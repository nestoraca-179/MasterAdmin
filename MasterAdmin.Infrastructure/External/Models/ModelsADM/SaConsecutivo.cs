namespace MasterAdmin.Infrastructure.External.Models.ModelsAdm;

public partial class SaConsecutivo
{
    /// <summary>
    /// Codigo de la empresa
    /// </summary>
    public string? CoEmp { get; set; }

    /// <summary>
    /// Codigo de la sucursal
    /// </summary>
    public string? CoSucur { get; set; }

    /// <summary>
    /// Codigo del consecutivo (campo calculado = igual al de sucursal o al de la empresa)
    /// </summary>
    public string Codigo { get; set; } = null!;

    /// <summary>
    /// Codigo de la serie (consecutivo)
    /// </summary>
    public string CoConsecutivo { get; set; } = null!;

    /// <summary>
    /// Valor del ultimo cosecutivo almacenado para un campo
    /// </summary>
    public string? CoSerie { get; set; }

    /// <summary>
    /// Codigo del usuario que ingreso el registro
    /// </summary>
    public string CoUsIn { get; set; } = null!;

    /// <summary>
    /// Fecha de insercion del registro
    /// </summary>
    public DateTime FeUsIn { get; set; }

    /// <summary>
    /// Codigo del usuario que hizo la ultima modificación en el registro
    /// </summary>
    public string CoUsMo { get; set; } = null!;

    /// <summary>
    /// Fecha de la ultima modificacion del registro
    /// </summary>
    public DateTime FeUsMo { get; set; }

    /// <summary>
    /// Marca de tiempo usada en el control de concurrencia
    /// </summary>
    public byte[] Validador { get; set; } = null!;

    /// <summary>
    /// Reservado por el sistema
    /// </summary>
    public string? Revisado { get; set; }

    /// <summary>
    /// Reservado por el sistema
    /// </summary>
    public string? Trasnfe { get; set; }

    /// <summary>
    /// Identificador Unico
    /// </summary>
    public Guid Rowguid { get; set; }

    /// <summary>
    /// Codigo de la sucursal donde fue ingresado el registro
    /// </summary>
    public string? CoSucuIn { get; set; }

    /// <summary>
    /// Codigo de la sucursal donde fue modificado por ultima vez el registro
    /// </summary>
    public string? CoSucuMo { get; set; }

    public virtual SaConsecutivoTipo CoConsecutivoNavigation { get; set; } = null!;

    public virtual ParEmp? CoEmpNavigation { get; set; }

    public virtual SaSerie? CoSerieNavigation { get; set; }

    public virtual SaSucursal? CoSucurNavigation { get; set; }
}
