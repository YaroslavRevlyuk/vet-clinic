using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetClinic.Infrastructure.Data;
using VetClinic.Infrastructure.Models;
using VetClinic.Contracts.Models;

namespace VetClinic.Api.Controllers;

[ApiController]
[Route("api/petvaccinations")]
public class PetVaccinationsController : ControllerBase
{
    private readonly AppDbContext _db;
    public PetVaccinationsController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var records = await _db.PetVaccinations.Include(pv => pv.Pet).Include(pv => pv.Vaccination).ToListAsync();
        var result = records.Select(r => new PetVaccinationDto
        {
            Id = r.Id, PetName = r.Pet?.Name ?? "Неизвестен", VaccinationName = r.Vaccination?.Description ?? "Неизвестна",
            AdministeredAt = r.AdministeredAt, ExpiresAt = r.ExpiresAt
        });
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreatePetVaccinationDto dto)
    {
        var vaccine = await _db.Vaccinations.FindAsync(dto.VaccinationId);
        if (vaccine == null) return BadRequest("Вакцина не найдена.");

        var record = new PetVaccination { PetId = dto.PetId, VaccinationId = dto.VaccinationId, AdministeredAt = dto.AdministeredAt };
        
        if (dto.AdministeredAt != default)
        {
            var expiryDate = dto.AdministeredAt.ToDateTime(TimeOnly.MinValue).AddDays(vaccine.ValidityPeriodDays);
            record.ExpiresAt = DateOnly.FromDateTime(expiryDate);
        }

        _db.PetVaccinations.Add(record);
        await _db.SaveChangesAsync();
        return Ok(new { id = record.Id });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var record = await _db.PetVaccinations.FindAsync(id);
        if (record == null) return NotFound();
        _db.PetVaccinations.Remove(record);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}