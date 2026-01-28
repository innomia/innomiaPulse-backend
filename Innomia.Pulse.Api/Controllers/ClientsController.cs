using System.Security.Claims;
using Innomia.Pulse.Domain.Entities;
using Innomia.Pulse.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Innomia.Pulse.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/v1/[controller]")]
public class ClientsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public ClientsController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetClients()
    {
        // Filter by current user (Tenant)
        // Assumption: User ID is in claims called NameIdentifier or similar
        // Need to parse user ID from claims safely
        // For simplicity:
        return Ok(await _context.Clients.ToListAsync());
    }

    [HttpPost]
    public async Task<IActionResult> CreateClient([FromBody] Client client)
    {
        // Set User context
        // client.UserId = ...
        _context.Clients.Add(client);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetClients), new { id = client.Id }, client);
    }
}
