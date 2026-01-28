namespace Innomia.Pulse.Application.DTOs.Auth;

public record LoginDto(string Email, string Password);
public record RegisterDto(string Email, string Password, string FullName);
public record AuthResponseDto(string Token, string Email, string Role);
