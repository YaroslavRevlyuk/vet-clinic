using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetClinic.Api.Controllers;
using VetClinic.Contracts.Models;
using VetClinic.Infrastructure.Data;
using VetClinic.Infrastructure.Models;
using Xunit;

namespace VetClinic.UnitTests;

public class PetsControllerTests
{
    // Вспомогательный метод: создаёт чистую БД в оперативной памяти для каждого теста
    private AppDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }

    [Fact]
    public async Task GetAll_ReturnsPetsWithOwnerAndBreedNames()
    {
        // Arrange (Подготовка данных)
        using var db = CreateInMemoryDbContext();
        var owner = new Owner { Id = 1, FullName = "Иванов И.И.", Phone = "+79990000000" };
        var species = new Species { Id = 1, Name = "Собака" };
        var breed = new Breed { Id = 1, Name = "Корги", SpeciesId = 1, Species = species };
        var pet = new Pet { Id = 1, Name = "Бублик", Weight = 12.5m, OwnerId = 1, Owner = owner, BreedId = 1, Breed = breed };

        db.AddRange(owner, species, breed, pet);
        await db.SaveChangesAsync();

        var controller = new PetsController(db);

        // Act (Выполнение действия)
        var actionResult = await controller.GetAll();

        // Assert (Проверка результата)
        var okResult = Assert.IsType<OkObjectResult>(actionResult);
        var pets = Assert.IsAssignableFrom<IEnumerable<PetDto>>(okResult.Value).ToList();

        Assert.Single(pets);
        Assert.Equal("Бублик", pets[0].Name);
        Assert.Equal("Иванов И.И.", pets[0].OwnerName);
        Assert.Equal("Корги", pets[0].BreedName);
    }

    [Fact]
    public async Task Create_AddsPetToDatabase_AndReturnsOk()
    {
        // Arrange
        using var db = CreateInMemoryDbContext();
        var controller = new PetsController(db);
        var dto = new CreatePetDto { Name = "Мурзик", Weight = 4.2m, OwnerId = 1 };

        // Act
        var result = await controller.Create(dto);

        // Assert
        Assert.IsType<OkObjectResult>(result);
        Assert.Equal(1, await db.Pets.CountAsync());
        var savedPet = await db.Pets.FirstAsync();
        Assert.Equal("Мурзик", savedPet.Name);
        Assert.Equal(4.2m, savedPet.Weight);
    }

    [Fact]
    public async Task UpdateWeight_ExistingPet_UpdatesWeightAndReturnsNoContent()
    {
        // Arrange
        using var db = CreateInMemoryDbContext();
        db.Pets.Add(new Pet { Id = 10, Name = "Рекс", Weight = 20.0m, OwnerId = 1 });
        await db.SaveChangesAsync();

        var controller = new PetsController(db);
        var updateDto = new UpdatePetWeightDto { Weight = 22.5m };

        // Act
        var result = await controller.UpdateWeight(10, updateDto);

        // Assert
        Assert.IsType<NoContentResult>(result);
        var updatedPet = await db.Pets.FindAsync(10);
        Assert.Equal(22.5m, updatedPet!.Weight);
    }

    [Fact]
    public async Task Delete_NonExistingPet_ReturnsNotFound()
    {
        // Arrange
        using var db = CreateInMemoryDbContext();
        var controller = new PetsController(db);

        // Act
        var result = await controller.Delete(999);

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }
}
