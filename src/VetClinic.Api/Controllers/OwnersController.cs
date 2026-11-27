using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetClinic.Infrastructure.Data;
using VetClinic.Infrastructure.Models;
using VetClinic.Contracts.Models;

namespace VetClinic.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OwnersController : ControllerBase
{
    private readonly AppDbContext _db;
    public OwnersController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var owners = await _db.Owners.ToListAsync();
        var result = owners.Select(o => new OwnerDto
        {
            Id = o.Id, FullName = o.FullName, Address = o.Address, Email = o.Email, Phone = o.Phone
        });
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateOwnerDto dto)
    {
        var owner = new Owner { FullName = dto.FullName, Address = dto.Address, Email = dto.Email, Phone = dto.Phone };
        _db.Owners.Add(owner);
        await _db.SaveChangesAsync();
        return Ok(new { id = owner.Id });
    }
}