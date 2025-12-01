namespace CarDealership.Core.Entities;

public class Purchase
{
    public int Id { get; set; }
    public int VehicleId { get; set; }
    public int CustomerId { get; set; }
    public decimal PurchasePrice { get; set; }
    public string Status { get; set; } = "Pending"; // Pending, Completed, Cancelled
    public DateTime RequestedAt { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAt { get; set; }
    
    // Navigation properties
    public Vehicle Vehicle { get; set; } = null!;
    public User Customer { get; set; } = null!;
}

