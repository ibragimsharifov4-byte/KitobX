using Application.DTOs;
using Application.Interfaces.Repositories;
using Application.Responses;
using Application.Services;
using Domain.Entities;
using Moq;
using Xunit;

namespace KitobX.UnitTests.Services;

public class BookServiceTests
{
    [Fact]
    public async Task Languages_ValidArguments_ReturnsRepositoryResult()
    {
        // Arrange
        var repository = new Mock<IBookRepository>();
        var ct = new CancellationToken(true);
        var expected = ApiResponse<List<string>>.Ok(["ru"]);
        repository.Setup(r => r.Languages(ct)).ReturnsAsync(expected).Verifiable(Times.Once);
        var service = new BookService(repository.Object);

        // Act
        var result = await service.Languages(ct);

        // Assert
        Assert.Same(expected, result);
        repository.Verify();
    }

    [Fact]
    public async Task PageAsync_ValidArguments_ReturnsRepositoryResult()
    {
        // Arrange
        var repository = new Mock<IBookRepository>();
        var filter = new BookFilter();
        var page = new PaginationFilter();
        var ct = new CancellationToken(true);
        var expected = new PagedResponse<BookDto>([], 1, 10, 0);
        repository.Setup(r => r.PageAsync(filter, page, ct)).ReturnsAsync(expected).Verifiable(Times.Once);
        var service = new BookService(repository.Object);

        // Act
        var result = await service.PageAsync(filter, page, ct);

        // Assert
        Assert.Same(expected, result);
        repository.Verify();
    }

    [Fact]
    public async Task GetAllAsync_ValidArguments_ReturnsMappedItems()
    {
        // Arrange
        var repository = new Mock<IBookRepository>();
        var filter = new BookFilter();
        repository.Setup(r => r.GetAllAsync(filter)).ReturnsAsync(new List<Book> { new Book { Id = 7 } }).Verifiable(Times.Once);
        var service = new BookService(repository.Object);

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
        var repository = new Mock<IBookRepository>();
        repository.Setup(r => r.GetByIdAsync(7)).ReturnsAsync(new Book { Id = 7 }).Verifiable(Times.Once);
        var service = new BookService(repository.Object);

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
        var repository = new Mock<IBookRepository>();
        var dto = new CreateBookDto { Title = "Sample" };
        repository.Setup(r => r.AddAsync(It.Is<Book>(x => x.Title == dto.Title &&
            x.AuthorName == dto.AuthorName &&
            x.Description == dto.Description &&
            x.Isbn == dto.Isbn &&
            x.Language == dto.Language &&
            x.Year == dto.Year &&
            x.CategoryId == dto.CategoryId &&
            x.GenreId == dto.GenreId))).ReturnsAsync(new Book { Id = 23 }).Verifiable(Times.Once);
        var service = new BookService(repository.Object);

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
        var repository = new Mock<IBookRepository>();
        var dto = new CreateBookDto { Title = "Sample" };
        repository.Setup(r => r.UpdateAsync(It.Is<Book>(x => x.Id == 7 &&
            x.Title == dto.Title &&
            x.AuthorName == dto.AuthorName &&
            x.Description == dto.Description &&
            x.Isbn == dto.Isbn &&
            x.Language == dto.Language &&
            x.Year == dto.Year &&
            x.CategoryId == dto.CategoryId &&
            x.GenreId == dto.GenreId))).ReturnsAsync(true).Verifiable(Times.Once);
        var service = new BookService(repository.Object);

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
        var repository = new Mock<IBookRepository>();
        repository.Setup(r => r.DeleteAsync(7)).ReturnsAsync(true).Verifiable(Times.Once);
        var service = new BookService(repository.Object);

        // Act
        var result = await service.DeleteAsync(7);

        // Assert
        Assert.True(result.Data);
        repository.Verify();
    }
}
