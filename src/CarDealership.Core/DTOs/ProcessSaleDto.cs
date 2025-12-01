using System.ComponentModel.DataAnnotations;

namespace CarDealership.Core.DTOs;

public class ProcessSaleDto
{
    [Required]
    public int PurchaseId { get; set; }
}

