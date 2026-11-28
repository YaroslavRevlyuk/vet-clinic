using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetClinic.Infrastructure.Data;
using VetClinic.Infrastructure.Models;
using VetClinic.Contracts.Models;

namespace VetClinic.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PetsController : ControllerBase
{
    private readonly AppDbContext _db;
    public PetsController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var pets = await _db.Pets.Include(p => p.Owner).Include(p => p.Breed).ToListAsync();
        var result = pets.Select(p => new PetDto
        {
            Id = p.Id,
            Name = p.Name,
            Weight = p.Weight,
            BirthDate = p.BirthDate,
            OwnerName = p.Owner?.FullName ?? "Неизвестен",
            BreedName = p.Breed?.Name ?? "Неизвестна"
        });
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreatePetDto dto)
    {
        var pet = new Pet
        {
            Name = dto.Name, Weight = dto.Weight, BirthDate = dto.BirthDate,
            OwnerId = dto.OwnerId, BreedId = dto.BreedId
        };
        _db.Pets.Add(pet);
        await _db.SaveChangesAsync();
        return Ok(new { id = pet.Id });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var pet = await _db.Pets.FindAsync(id);
        if (pet == null) return NotFound();
        _db.Pets.Remove(pet);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpPut("{id}/weight")]
    public async Task<IActionResult> UpdateWeight(int id, [FromBody] UpdatePetWeightDto dto)
    {
        var pet = await _db.Pets.FindAsync(id);
        if (pet == null) return NotFound(new { message = "Питомец не найден" });

        pet.Weight = dto.Weight;
        await _db.SaveChangesAsync();
        
        return NoContent(); // 204 - успешно обновлено
    }
}