using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetClinic.Infrastructure.Data;

namespace VetClinic.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PetsController : ControllerBase
{
    private readonly AppDbContext _db;
    public PetsController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var pets = await _db.Pets
            .Include(p => p.Owner)
            .Include(p => p.Breed)
            .ThenInclude(b => b.Species)
            .ToListAsync();

        return Ok(pets);
    }
}