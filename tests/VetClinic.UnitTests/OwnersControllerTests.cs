using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetClinic.Api.Controllers;
using VetClinic.Contracts.Models;
using VetClinic.Infrastructure.Data;
using VetClinic.Infrastructure.Models;
using Xunit;

namespace VetClinic.UnitTests;

public class OwnersControllerTests
{
    private AppDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }

    [Fact]
    public async Task GetAll_WhenDatabaseIsEmpty_ReturnsEmptyList()
    {
        // Arrange
        using var db = CreateInMemoryDbContext();
        var controller = new OwnersController(db);

        // Act
        var actionResult = await controller.GetAll();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(actionResult);
        var owners = Assert.IsAssignableFrom<IEnumerable<OwnerDto>>(okResult.Value);
        Assert.Empty(owners);
    }

    [Fact]
    public async Task GetAll_ReturnsAllOwnersMappedToDto()
    {
        // Arrange
        using var db = CreateInMemoryDbContext();
        db.Owners.AddRange(
            new Owner { Id = 1, FullName = "Петров П.П.", Phone = "+79001112233", Email = "petrov@mail.ru", Address = "ул. Ленина, 1" },
            new Owner { Id = 2, FullName = "Сидорова А.А.", Phone = "+79004445566" }
        );
        await db.SaveChangesAsync();

        var controller = new OwnersController(db);

        // Act
        var actionResult = await controller.GetAll();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(actionResult);
        var owners = Assert.IsAssignableFrom<IEnumerable<OwnerDto>>(okResult.Value).ToList();

        Assert.Equal(2, owners.Count);
        Assert.Equal("Петров П.П.", owners[0].FullName);
        Assert.Equal("petrov@mail.ru", owners[0].Email);
        Assert.Null(owners[1].Address);

    }

    [Fact]
    public async Task Create_AddsOwnerToDatabase_AndReturnsOk()
    {
        // Arrange
        using var db = CreateInMemoryDbContext();
        var controller = new OwnersController(db);
        var dto = new CreateOwnerDto
        {
            FullName = "Смирнов В.В.",
            Phone = "+79998887766",
            Email = "smirnov@test.ru",
            Address = "пр. Мира, 10"
        };

        // Act
        var result = await controller.Create(dto);

        // Assert
        Assert.IsType<OkObjectResult>(result);
        Assert.Equal(1, await db.Owners.CountAsync());
        
        var savedOwner = await db.Owners.FirstAsync();
        Assert.Equal("Смирнов В.В.", savedOwner.FullName);
        Assert.Equal("+79998887766", savedOwner.Phone);
        Assert.Equal("smirnov@test.ru", savedOwner.Email);
        Assert.Equal("пр. Мира, 10", savedOwner.Address);
    }
}
