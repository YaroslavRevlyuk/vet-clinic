using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetClinic.Infrastructure.Data;
using VetClinic.Infrastructure.Models; // Убедись, что это пространство имен правильное (там лежит класс Pet)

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

    // 1. READ ALL (Получить всех питомцев)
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

    // 2. READ ONE (Получить одного питомца по ID)
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var pet = await _db.Pets
            .Include(p => p.Owner)
            .Include(p => p.Breed)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (pet == null)
        {
            return NotFound(new { message = $"Питомец с ID {id} не найден" });
        }

        return Ok(pet);
    }

    // 3. CREATE (Добавить питомца)
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Pet pet)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        _db.Pets.Add(pet);
        await _db.SaveChangesAsync();

        // Возвращаем код 201 и созданного питомца
        return CreatedAtAction(nameof(GetById), new { id = pet.Id }, pet);
    }

    // 4. UPDATE (Обновить данные питомца)
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] Pet updatedPet)
    {
        if (id != updatedPet.Id)
        {
            return BadRequest(new { message = "ID в URL не совпадает с ID в теле запроса" });
        }

        var existingPet = await _db.Pets.FindAsync(id);
        if (existingPet == null)
        {
            return NotFound(new { message = $"Питомец с ID {id} не найден" });
        }

        // Обновляем поля
        existingPet.Name = updatedPet.Name;
        existingPet.OwnerId = updatedPet.OwnerId;
        existingPet.BreedId = updatedPet.BreedId;
        existingPet.BirthDate = updatedPet.BirthDate;
        existingPet.Weight = updatedPet.Weight;
        existingPet.Notes = updatedPet.Notes;

        await _db.SaveChangesAsync();
        return NoContent(); // 204 - успешно обновлено
    }

    // 5. DELETE (Удалить питомца)
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var pet = await _db.Pets.FindAsync(id);
        if (pet == null)
        {
            return NotFound(new { message = $"Питомец с ID {id} не найден" });
        }

        _db.Pets.Remove(pet);
        await _db.SaveChangesAsync();
        return NoContent(); // 204 - успешно удалено
    }
}