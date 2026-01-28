using Innomia.Pulse.Domain.Entities;

namespace Innomia.Pulse.Application.Interfaces;

public interface IAuthService
{
    Task<string> Login(string email, string password);
    Task<User> Register(string email, string password, string fullName);
}
