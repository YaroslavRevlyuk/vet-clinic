using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetClinic.Infrastructure.Data;
using VetClinic.Contracts.Models;

namespace VetClinic.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VetsController : ControllerBase
{
    private readonly AppDbContext _db;
    public VetsController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var vets = await _db.Vets.ToListAsync();
        var result = vets.Select(v => new VetDto { Id = v.Id, FullName = v.FullName });
        return Ok(result);
    }
}