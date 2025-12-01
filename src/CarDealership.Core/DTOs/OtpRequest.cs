using System.ComponentModel.DataAnnotations;

namespace CarDealership.Core.DTOs;

public class OtpRequest
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;
    
    [Required]
    public string Purpose { get; set; } = string.Empty; // Login, Register, PurchaseRequest, UpdateVehicle
}

