using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetClinic.Api.Controllers;
using VetClinic.Contracts.Models;
using VetClinic.Infrastructure.Data;
using VetClinic.Infrastructure.Models;
using Xunit;

namespace VetClinic.UnitTests;

public class DictionariesControllersTests
{
    private AppDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }

    [Fact]
    public async Task VetsController_GetAll_ReturnsVetsList()
    {
        // Arrange
        using var db = CreateInMemoryDbContext();
        db.Vets.AddRange(
            new Vet { Id = 1, FullName = "Иванова М.С." },
            new Vet { Id = 2, FullName = "Смирнов А.В." }
        );
        await db.SaveChangesAsync();

        var controller = new VetsController(db);

        // Act
        var result = await controller.GetAll();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var vets = Assert.IsAssignableFrom<IEnumerable<VetDto>>(okResult.Value).ToList();

        Assert.Equal(2, vets.Count);
        Assert.Equal("Иванова М.С.", vets.First().FullName);
    }

    [Fact]
    public async Task BreedsController_GetAll_ReturnsBreedsWithSpeciesName()
    {
        // Arrange
        using var db = CreateInMemoryDbContext();
        var species = new Species { Id = 1, Name = "Кошка" };
        var breed = new Breed { Id = 1, Name = "Сиамская", SpeciesId = 1, Species = species };

        db.AddRange(species, breed);
        await db.SaveChangesAsync();

        var controller = new BreedsController(db);

        // Act
        var result = await controller.GetAll();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var breeds = Assert.IsAssignableFrom<IEnumerable<BreedDto>>(okResult.Value).ToList();

        Assert.Single(breeds);
        var first = breeds.First();
        Assert.Equal("Сиамская", first.Name);
        Assert.Equal("Кошка", first.SpeciesName);
    }

    [Fact]
    public async Task ServicesController_GetAll_ReturnsServicesWithPrices()
    {
        // Arrange
        using var db = CreateInMemoryDbContext();
        db.Services.Add(new Service { Id = 1, Name = "Первичный осмотр", CategoryId = 1, Price = 1500m });
        await db.SaveChangesAsync();

        var controller = new ServicesController(db);

        // Act
        var result = await controller.GetAll();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var services = Assert.IsAssignableFrom<IEnumerable<ServiceDto>>(okResult.Value).ToList();

        Assert.Single(services);
        var first = services.First();
        Assert.Equal("Первичный осмотр", first.Name);
        Assert.Equal(1500m, first.Price);
    }

    [Fact]
    public async Task VaccinationsController_GetAll_ReturnsVaccinationsList()
    {
        // Arrange
        using var db = CreateInMemoryDbContext();
        db.Vaccinations.Add(new Vaccination { Id = 1, Description = "Нобивак", ValidityPeriodDays = 365 });
        await db.SaveChangesAsync();

        var controller = new VaccinationsController(db);

        // Act
        var result = await controller.GetAll();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var vaccinations = Assert.IsAssignableFrom<IEnumerable<VaccinationDto>>(okResult.Value).ToList();

        Assert.Single(vaccinations);
        var first = vaccinations.First();
        Assert.Equal("Нобивак", first.Description);
        Assert.Equal(365, first.ValidityPeriodDays);
    }
}
