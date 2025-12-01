using System.ComponentModel.DataAnnotations;

namespace CarDealership.Core.DTOs;

public class PurchaseRequestDto
{
    [Required]
    public int VehicleId { get; set; }
    
    [Required]
    public string OtpCode { get; set; } = string.Empty;
}

