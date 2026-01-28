using System.ComponentModel.DataAnnotations;
using Innomia.Pulse.Domain.Constants;

namespace Innomia.Pulse.Domain.Entities;

public class User
{
    public Guid Id { get; set; }
    
    [Required]
    public string Email { get; set; } = string.Empty;
    
    [Required]
    public string PasswordHash { get; set; } = string.Empty;
    
    public string FullName { get; set; } = string.Empty;
    
    public string Role { get; set; } = Roles.Client;
    
    public Subscription? Subscription { get; set; }
    
    // Navigation for data ownership
    public ICollection<Client> Clients { get; set; } = new List<Client>();
    public ICollection<Product> Products { get; set; } = new List<Product>();
    public ICollection<Sale> Sales { get; set; } = new List<Sale>();
}
