using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetClinic.Infrastructure.Data;
using VetClinic.Contracts.Models;

namespace VetClinic.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BreedsController : ControllerBase
{
    private readonly AppDbContext _db;
    public BreedsController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var breeds = await _db.Breeds.Include(b => b.Species).ToListAsync();
        var result = breeds.Select(b => new BreedDto { Id = b.Id, Name = b.Name, SpeciesName = b.Species?.Name ?? "Неизвестен" });
        return Ok(result);
    }
}