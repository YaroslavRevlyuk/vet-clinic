using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetClinic.Infrastructure.Data;
using VetClinic.Infrastructure.Models;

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
        // Подгружаем инфу о питомце и самой вакцине
        var records = await _db.PetVaccinations
            .Include(pv => pv.Pet)
            .Include(pv => pv.Vaccination)
            .ToListAsync();
        return Ok(records);
    }

        [HttpPost]
    public async Task<IActionResult> Create([FromBody] PetVaccination record)
    {
        // 1. Находим вакцину в базе, чтобы узнать её срок действия
        var vaccine = await _db.Vaccinations.FindAsync(record.VaccinationId);
        
        if (vaccine == null)
        {
            return BadRequest("Вакцина с таким ID не найдена.");
        }

        // 2. Автоматически рассчитываем дату окончания
        if (record.AdministeredAt != default)
        {
            var adminDate = record.AdministeredAt.ToDateTime(TimeOnly.MinValue);
            var expiryDate = adminDate.AddDays(vaccine.ValidityPeriodDays);
            record.ExpiresAt = DateOnly.FromDateTime(expiryDate);
        }

        // 3. Сохраняем
        _db.PetVaccinations.Add(record);
        await _db.SaveChangesAsync();
        
        return Ok(record);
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