using System.ComponentModel.DataAnnotations;

namespace Innomia.Pulse.Domain.Entities;

public class Product
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; } // Owner
    
    [Required]
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    
    // Navigation
    public User User { get; set; } = null!;
}
