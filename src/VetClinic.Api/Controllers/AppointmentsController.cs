using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetClinic.Infrastructure.Data;
using VetClinic.Infrastructure.Models;
using VetClinic.Contracts.Models;

namespace VetClinic.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AppointmentsController : ControllerBase
{
    private readonly AppDbContext _db;

    public AppointmentsController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var appointments = await _db.Appointments
            .Include(a => a.Pet)
            .Include(a => a.Vet)
            .ToListAsync();

        var result = appointments.Select(a => new AppointmentDto
        {
            Id = a.Id,
            PetName = a.Pet?.Name ?? "Неизвестен",
            VetName = a.Vet?.FullName ?? "Неизвестен",
            ScheduledAt = a.ScheduledAt,
            Status = a.Status
        });

        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateAppointmentDto dto)
    {
        var appointment = new Appointment
        {
            PetId = dto.PetId,
            VetId = dto.VetId,
            ScheduledAt = dto.ScheduledAt,
            Status = "Scheduled" // По умолчанию
        };

        _db.Appointments.Add(appointment);
        await _db.SaveChangesAsync();

        return Ok(new { id = appointment.Id });
    }
}