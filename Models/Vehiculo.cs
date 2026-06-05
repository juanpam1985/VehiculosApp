using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VehiculosApp.Models;

public class Vehiculo
{
    [Key]
    public int VehiculoId { get; set; }

    [Required]
    [StringLength(100)]
    public string Modelo { get; set; } = string.Empty;

    [Display(Name = "Año")]
    public int Anio { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal Precio { get; set; }

    [Display(Name = "Marca")]
    public int MarcaId { get; set; }

    // Relación: cada vehículo pertenece a una marca.
    [ForeignKey("MarcaId")]
    public Marca? Marca { get; set; }
}
