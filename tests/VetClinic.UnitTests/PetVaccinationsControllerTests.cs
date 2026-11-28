using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetClinic.Api.Controllers;
using VetClinic.Contracts.Models;
using VetClinic.Infrastructure.Data;
using VetClinic.Infrastructure.Models;
using Xunit;

namespace VetClinic.UnitTests;

public class PetVaccinationsControllerTests
{
    private AppDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }

    [Fact]
    public async Task GetAll_ReturnsRecordsWithPetAndVaccinationNames()
    {
        // Arrange
        using var db = CreateInMemoryDbContext();
        var pet = new Pet { Id = 1, Name = "Бобик", OwnerId = 1 };
        var vaccination = new Vaccination { Id = 1, Description = "Бешенство", ValidityPeriodDays = 365 };
        var record = new PetVaccination
        {
            Id = 1,
            PetId = 1,
            Pet = pet,
            VaccinationId = 1,
            Vaccination = vaccination,
            AdministeredAt = new DateOnly(2026, 1, 10),
            ExpiresAt = new DateOnly(2027, 1, 10)
        };

        db.AddRange(pet, vaccination, record);
        await db.SaveChangesAsync();

        var controller = new PetVaccinationsController(db);

        // Act
        var actionResult = await controller.GetAll();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(actionResult);
        var items = Assert.IsAssignableFrom<IEnumerable<PetVaccinationDto>>(okResult.Value).ToList();

        Assert.Single(items);
        var firstItem = items.First();
        Assert.Equal("Бобик", firstItem.PetName);
        Assert.Equal("Бешенство", firstItem.VaccinationName);
        Assert.Equal(new DateOnly(2027, 1, 10), firstItem.ExpiresAt);
    }

    [Fact]
    public async Task Create_WhenVaccinationNotFound_ReturnsBadRequest()
    {
        // Arrange
        using var db = CreateInMemoryDbContext();
        var controller = new PetVaccinationsController(db);
        var dto = new CreatePetVaccinationDto
        {
            PetId = 1,
            VaccinationId = 999,
            AdministeredAt = new DateOnly(2026, 5, 1)
        };

        // Act
        var result = await controller.Create(dto);

        // Assert
        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Вакцина не найдена.", badRequest.Value);
    }

    [Fact]
    public async Task Create_ValidVaccination_CalculatesExpiresAtAndSaves()
    {
        // Arrange
        using var db = CreateInMemoryDbContext();
        db.Vaccinations.Add(new Vaccination { Id = 5, Description = "Комплексная", ValidityPeriodDays = 30 });
        await db.SaveChangesAsync();

        var controller = new PetVaccinationsController(db);
        var dto = new CreatePetVaccinationDto
        {
            PetId = 1,
            VaccinationId = 5,
            AdministeredAt = new DateOnly(2026, 5, 1)
        };

        // Act
        var result = await controller.Create(dto);

        // Assert
        Assert.IsType<OkObjectResult>(result);
        var saved = await db.PetVaccinations.FirstAsync();
        Assert.Equal(new DateOnly(2026, 5, 31), saved.ExpiresAt);
    }

    [Fact]
    public async Task Delete_ExistingRecord_RemovesAndReturnsNoContent()
    {
        // Arrange
        using var db = CreateInMemoryDbContext();
        db.PetVaccinations.Add(new PetVaccination
        {
            Id = 7,
            PetId = 1,
            VaccinationId = 1,
            AdministeredAt = new DateOnly(2026, 1, 1)
        });
        await db.SaveChangesAsync();

        var controller = new PetVaccinationsController(db);

        // Act
        var result = await controller.Delete(7);

        // Assert
        Assert.IsType<NoContentResult>(result);
        Assert.Empty(db.PetVaccinations);
    }
}