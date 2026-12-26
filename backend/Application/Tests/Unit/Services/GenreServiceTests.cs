using Application.DTOs;
using Application.Interfaces.Repositories;
using Application.Services;
using Domain.Entities;
using Moq;
using Xunit;

namespace KitobX.UnitTests.Services;

public class GenreServiceTests
{
    [Fact]
    public async Task GetAllAsync_ValidArguments_ReturnsMappedItems()
    {
        // Arrange
        var repository = new Mock<IGenreRepository>();
        var filter = new GenreFilter();
        repository.Setup(r => r.GetAllAsync(filter)).ReturnsAsync(new List<Genre> { new Genre { Id = 7 } }).Verifiable(Times.Once);
        var service = new GenreService(repository.Object);

        // Act
        var result = await service.GetAllAsync(filter);

        // Assert
        Assert.Equal(7, Assert.Single(result.Data!).Id);
        repository.Verify();
    }

    [Fact]
    public async Task GetByIdAsync_ValidArguments_ReturnsMappedItem()
    {
        // Arrange
        var repository = new Mock<IGenreRepository>();
        repository.Setup(r => r.GetByIdAsync(7)).ReturnsAsync(new Genre { Id = 7 }).Verifiable(Times.Once);
        var service = new GenreService(repository.Object);

        // Act
        var result = await service.GetByIdAsync(7);

        // Assert
        Assert.Equal(7, result.Data!.Id);
        repository.Verify();
    }

    [Fact]
    public async Task CreateAsync_ValidArguments_ReturnsNewId()
    {
        // Arrange
        var repository = new Mock<IGenreRepository>();
        var dto = new CreateGenreDto { Name = "Sample" };
        repository.Setup(r => r.AddAsync(It.Is<Genre>(x => x.Name == dto.Name))).ReturnsAsync(new Genre { Id = 23 }).Verifiable(Times.Once);
        var service = new GenreService(repository.Object);

        // Act
        var result = await service.CreateAsync(dto);

        // Assert
        Assert.Equal(23, result.Data);
        repository.Verify();
    }

    [Fact]
    public async Task UpdateAsync_ValidArguments_ReturnsSuccess()
    {
        // Arrange
        var repository = new Mock<IGenreRepository>();
        var dto = new CreateGenreDto { Name = "Sample" };
        repository.Setup(r => r.UpdateAsync(It.Is<Genre>(x => x.Id == 7 &&
            x.Name == dto.Name))).ReturnsAsync(true).Verifiable(Times.Once);
        var service = new GenreService(repository.Object);

        // Act
        var result = await service.UpdateAsync(7, dto);

        // Assert
        Assert.True(result.Data);
        repository.Verify();
    }

    [Fact]
    public async Task DeleteAsync_ValidArguments_ReturnsSuccess()
    {
        // Arrange
        var repository = new Mock<IGenreRepository>();
        repository.Setup(r => r.DeleteAsync(7)).ReturnsAsync(true).Verifiable(Times.Once);
        var service = new GenreService(repository.Object);

        // Act
        var result = await service.DeleteAsync(7);

        // Assert
        Assert.True(result.Data);
        repository.Verify();
    }
}
