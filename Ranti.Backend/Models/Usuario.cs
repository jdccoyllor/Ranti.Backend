using System.ComponentModel.DataAnnotations;

namespace Ranti.Backend.Models;

public class Usuario
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(150)]
    public string NombreCompleto { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    public string Telefono { get; set; } = string.Empty;

    [Required]
    [StringLength(8)]
    public string Dni { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string Rol { get; set; } = string.Empty; // "Productor", "Comprador", "Transportista", "Administrador"

    [StringLength(100)]
    public string? Distrito { get; set; } // Crucial para la búsqueda del comprador

    [StringLength(250)]
    public string? UbicacionGpsAproximada { get; set; } // "Latitud, Longitud" de la chacra/puesto

    // Campos de Verificación para el Productor (Controlado por el Administrador)
    public bool EstaVerificado { get; set; } = false;

    public string? FotoVerificacionUrl { get; set; } // Ruta de la foto offline guardada en el servidor

    public string? ReferenciasComunales { get; set; }

    // Propiedades de navegación (Relaciones)
    //public virtual ICollection<Producto> Productos { get; set; } = new List<Producto>();
    //public virtual ICollection<RutaTransportista> Rutas { get; set; } = new List<RutaTransportista>();
}