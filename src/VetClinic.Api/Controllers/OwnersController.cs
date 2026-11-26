using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetClinic.Infrastructure.Data;
using VetClinic.Infrastructure.Models;

namespace VetClinic.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OwnersController : ControllerBase
{
    private readonly AppDbContext _db;

    public OwnersController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var owners = await _db.Owners.ToListAsync();
        return Ok(owners);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Owner owner)
    {
        _db.Owners.Add(owner);
        await _db.SaveChangesAsync();
        return Ok(owner);
    }
}