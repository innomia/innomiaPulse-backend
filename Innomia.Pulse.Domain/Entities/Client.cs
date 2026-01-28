using System.ComponentModel.DataAnnotations;

namespace Innomia.Pulse.Domain.Entities;

public class Client
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; } // Owner
    
    [Required]
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    
    // Navigation
    public User User { get; set; } = null!;
}
