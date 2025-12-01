using System.ComponentModel.DataAnnotations;

namespace CarDealership.Core.DTOs;

public class UpdateVehicleDto
{
    [StringLength(50)]
    public string? Make { get; set; }
    
    [StringLength(50)]
    public string? Model { get; set; }
    
    [Range(1900, 2100)]
    public int? Year { get; set; }
    
    [Range(0, double.MaxValue)]
    public decimal? Price { get; set; }
    
    [StringLength(30)]
    public string? Color { get; set; }
    
    [Range(0, int.MaxValue)]
    public int? Mileage { get; set; }
    
    [StringLength(17)]
    public string? Chassis { get; set; }
    
    [StringLength(1000)]
    public string? Description { get; set; }
    
    public bool? IsAvailable { get; set; }
    
    [Required]
    public string OtpCode { get; set; } = string.Empty;
}

