using Innomia.Pulse.Application.DTOs.Auth;
using Innomia.Pulse.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Innomia.Pulse.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        var token = await _authService.Login(dto.Email, dto.Password);
        if (string.IsNullOrEmpty(token))
            return Unauthorized("Invalid credentials");

        return Ok(new AuthResponseDto(token, dto.Email, "User"));
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto dto)
    {
        try 
        {
            var user = await _authService.Register(dto.Email, dto.Password, dto.FullName);
            return Ok(user);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
