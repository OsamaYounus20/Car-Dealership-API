using System.ComponentModel.DataAnnotations;

namespace CarDealership.Core.DTOs;

public class LoginRequest
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;
    
    [Required]
    public string Password { get; set; } = string.Empty;
    
    [Required]
    public string OtpCode { get; set; } = string.Empty;
}

