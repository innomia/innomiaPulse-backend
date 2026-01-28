namespace Innomia.Pulse.Domain.Entities;

public class SaleItem
{
    public Guid Id { get; set; }
    public Guid SaleId { get; set; }
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty; // Snapshot
    public decimal UnitPrice { get; set; } // Snapshot
    public int Quantity { get; set; }
    
    // Navigation
    public Sale Sale { get; set; } = null!;
}
