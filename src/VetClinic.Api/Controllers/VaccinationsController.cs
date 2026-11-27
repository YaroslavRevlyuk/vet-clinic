using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetClinic.Infrastructure.Data;
using VetClinic.Contracts.Models;

namespace VetClinic.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VaccinationsController : ControllerBase
{
    private readonly AppDbContext _db;
    public VaccinationsController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var vaccinations = await _db.Vaccinations.ToListAsync();
        var result = vaccinations.Select(v => new VaccinationDto { Id = v.Id, Description = v.Description, ValidityPeriodDays = v.ValidityPeriodDays });
        return Ok(result);
    }
}