using System.ComponentModel.DataAnnotations;

namespace VehiculosApp.Models;

public class Marca
{
    [Key]
    public int MarcaId { get; set; }

    [Required]
    [StringLength(100)]
    [Display(Name = "Nombre de la marca")]
    public string Nombre { get; set; } = string.Empty;

    [Required]
    [StringLength(80)]
    [Display(Name = "País de origen")]
    public string PaisOrigen { get; set; } = string.Empty;

    [Display(Name = "Año de fundación")]
    public int AnioFundacion { get; set; }

    [Display(Name = "Activo")]
    public bool Estado { get; set; }

    // Relación: una marca puede tener varios vehículos.
    public ICollection<Vehiculo>? Vehiculos { get; set; }
}
