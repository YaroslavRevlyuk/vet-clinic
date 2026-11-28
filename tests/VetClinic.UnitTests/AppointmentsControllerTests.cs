using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetClinic.Api.Controllers;
using VetClinic.Contracts.Models;
using VetClinic.Infrastructure.Data;
using VetClinic.Infrastructure.Models;
using Xunit;

namespace VetClinic.UnitTests;

public class AppointmentsControllerTests
{
    private AppDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }

    [Fact]
    public async Task GetAll_ReturnsAppointmentsWithPetAndVetNames()
    {
        // Arrange
        using var db = CreateInMemoryDbContext();
        var pet = new Pet { Id = 1, Name = "Шарик", OwnerId = 1 };
        var vet = new Vet { Id = 2, FullName = "Др. Айболит" };
        var scheduledTime = new DateTime(2026, 12, 1, 14, 30, 0);

        var appointment = new Appointment
        {
            Id = 10,
            PetId = 1,
            Pet = pet,
            VetId = 2,
            Vet = vet,
            ScheduledAt = scheduledTime,
            Status = "Scheduled"
        };

        db.AddRange(pet, vet, appointment);
        await db.SaveChangesAsync();

        var controller = new AppointmentsController(db);

        // Act
        var actionResult = await controller.GetAll();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(actionResult);
        var items = Assert.IsAssignableFrom<IEnumerable<AppointmentDto>>(okResult.Value).ToList();

        Assert.Single(items);
        var first = items.First();
        Assert.Equal("Шарик", first.PetName);
        Assert.Equal("Др. Айболит", first.VetName);
        Assert.Equal(scheduledTime, first.ScheduledAt);
        Assert.Equal("Scheduled", first.Status);
    }

    [Fact]
    public async Task Create_SetsDefaultStatusScheduled_AndSavesToDatabase()
    {
        // Arrange
        using var db = CreateInMemoryDbContext();
        var controller = new AppointmentsController(db);
        var scheduledTime = new DateTime(2026, 12, 5, 10, 0, 0);

        var dto = new CreateAppointmentDto
        {
            PetId = 3,
            VetId = 4,
            ScheduledAt = scheduledTime
        };

        // Act
        var result = await controller.Create(dto);

        // Assert
        Assert.IsType<OkObjectResult>(result);
        Assert.Equal(1, await db.Appointments.CountAsync());

        var saved = await db.Appointments.FirstAsync();
        Assert.Equal(3, saved.PetId);
        Assert.Equal(4, saved.VetId);
        Assert.Equal(scheduledTime, saved.ScheduledAt);
        Assert.Equal("Scheduled", saved.Status);
    }
}
