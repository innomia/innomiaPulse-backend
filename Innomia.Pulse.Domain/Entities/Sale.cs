namespace Innomia.Pulse.Domain.Entities;

public class Sale
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public Guid ClientId { get; set; }
    public decimal Total { get; set; }
    public DateTime Date { get; set; }
    
    // Navigation
    public User User { get; set; } = null!;
    public Client Client { get; set; } = null!;
    public ICollection<SaleItem> Items { get; set; } = new List<SaleItem>();
}
