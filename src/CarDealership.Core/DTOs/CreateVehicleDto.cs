using System.ComponentModel.DataAnnotations;

namespace CarDealership.Core.DTOs;

public class CreateVehicleDto
{
    [Required]
    [StringLength(50)]
    public string Make { get; set; } = string.Empty;
    
    [Required]
    [StringLength(50)]
    public string Model { get; set; } = string.Empty;
    
    [Required]
    [Range(1900, 2100)]
    public int Year { get; set; }
    
    [Required]
    [Range(0, double.MaxValue)]
    public decimal Price { get; set; }
    
    [Required]
    [StringLength(30)]
    public string Color { get; set; } = string.Empty;
    
    [Required]
    [Range(0, int.MaxValue)]
    public int Mileage { get; set; }
    
    [Required]
    [StringLength(17)]
    public string Chassis { get; set; } = string.Empty;
    
    [StringLength(1000)]
    public string Description { get; set; } = string.Empty;
}

