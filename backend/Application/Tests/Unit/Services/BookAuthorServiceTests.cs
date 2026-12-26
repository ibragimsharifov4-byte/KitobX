using Application.DTOs;
using Application.Interfaces.Repositories;
using Application.Services;
using Domain.Entities;
using Moq;
using Xunit;

namespace KitobX.UnitTests.Services;

public class BookAuthorServiceTests
{
    [Fact]
    public async Task GetAllAsync_ValidArguments_ReturnsMappedItems()
    {
        // Arrange
        var repository = new Mock<IBookAuthorRepository>();
        var filter = new BookAuthorFilter();
        repository.Setup(r => r.GetAllAsync(filter)).ReturnsAsync(new List<BookAuthor> { new BookAuthor { Id = 7 } }).Verifiable(Times.Once);
        var service = new BookAuthorService(repository.Object);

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
        var repository = new Mock<IBookAuthorRepository>();
        repository.Setup(r => r.GetByIdAsync(7)).ReturnsAsync(new BookAuthor { Id = 7 }).Verifiable(Times.Once);
        var service = new BookAuthorService(repository.Object);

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
        var repository = new Mock<IBookAuthorRepository>();
        var dto = new CreateBookAuthorDto { BookId = 13 };
        repository.Setup(r => r.AddAsync(It.Is<BookAuthor>(x => x.BookId == dto.BookId &&
            x.AuthorId == dto.AuthorId))).ReturnsAsync(new BookAuthor { Id = 23 }).Verifiable(Times.Once);
        var service = new BookAuthorService(repository.Object);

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
        var repository = new Mock<IBookAuthorRepository>();
        var dto = new CreateBookAuthorDto { BookId = 13 };
        repository.Setup(r => r.UpdateAsync(It.Is<BookAuthor>(x => x.Id == 7 &&
            x.BookId == dto.BookId &&
            x.AuthorId == dto.AuthorId))).ReturnsAsync(true).Verifiable(Times.Once);
        var service = new BookAuthorService(repository.Object);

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
        var repository = new Mock<IBookAuthorRepository>();
        repository.Setup(r => r.DeleteAsync(7)).ReturnsAsync(true).Verifiable(Times.Once);
        var service = new BookAuthorService(repository.Object);

        // Act
        var result = await service.DeleteAsync(7);

        // Assert
        Assert.True(result.Data);
        repository.Verify();
    }
}
