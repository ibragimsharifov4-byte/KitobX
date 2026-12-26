using Application.DTOs;
using Application.Interfaces.Repositories;
using Application.Responses;
using Application.Services;
using Domain.Entities;
using Moq;
using Xunit;

namespace KitobX.UnitTests.Services;

public class BookListingServiceTests
{
    [Fact]
    public async Task PageAsync_ValidArguments_ReturnsRepositoryResult()
    {
        // Arrange
        var repository = new Mock<IBookListingRepository>();
        var filter = new BookListingFilter();
        var page = new PaginationFilter();
        var ct = new CancellationToken(true);
        var expected = new PagedResponse<BookListingDto>([], 1, 10, 0);
        repository.Setup(r => r.PageAsync(filter, page, ct)).ReturnsAsync(expected).Verifiable(Times.Once);
        var service = new BookListingService(repository.Object);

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
        var repository = new Mock<IBookListingRepository>();
        var filter = new BookListingFilter();
        repository.Setup(r => r.GetAllAsync(filter)).ReturnsAsync(new List<BookListing> { new BookListing { Id = 7 } }).Verifiable(Times.Once);
        var service = new BookListingService(repository.Object);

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
        var repository = new Mock<IBookListingRepository>();
        repository.Setup(r => r.GetByIdAsync(7)).ReturnsAsync(new BookListing { Id = 7 }).Verifiable(Times.Once);
        var service = new BookListingService(repository.Object);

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
        var repository = new Mock<IBookListingRepository>();
        var dto = new CreateBookListingDto { BookId = 13 };
        repository.Setup(r => r.AddAsync(It.Is<BookListing>(x => x.BookId == dto.BookId &&
            x.UserId == (dto.UserId ?? "") &&
            x.Price == dto.Price &&
            x.City == dto.City &&
            x.District == dto.District &&
            x.Phone == dto.Phone &&
            x.WhatsApp == dto.WhatsApp &&
            x.Condition == dto.Condition &&
            x.Type == dto.Type &&
            x.Status == dto.Status))).ReturnsAsync(new BookListing { Id = 23 }).Verifiable(Times.Once);
        var service = new BookListingService(repository.Object);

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
        var repository = new Mock<IBookListingRepository>();
        var dto = new CreateBookListingDto { BookId = 13 };
        repository.Setup(r => r.UpdateAsync(It.Is<BookListing>(x => x.Id == 7 &&
            x.BookId == dto.BookId &&
            x.UserId == (dto.UserId ?? "") &&
            x.Price == dto.Price &&
            x.City == dto.City &&
            x.District == dto.District &&
            x.Phone == dto.Phone &&
            x.WhatsApp == dto.WhatsApp &&
            x.Condition == dto.Condition &&
            x.Type == dto.Type &&
            x.Status == dto.Status))).ReturnsAsync(true).Verifiable(Times.Once);
        var service = new BookListingService(repository.Object);

        // Act
        var result = await service.UpdateAsync(7, dto);

        // Assert
        Assert.True(result.Data);
        repository.Verify();
    }

    [Fact]
    public async Task AddViewAsync_ValidArguments_ReturnsSuccess()
    {
        // Arrange
        var repository = new Mock<IBookListingRepository>();
        repository.Setup(r => r.AddViewAsync(7)).ReturnsAsync(true).Verifiable(Times.Once);
        var service = new BookListingService(repository.Object);

        // Act
        var result = await service.AddViewAsync(7);

        // Assert
        Assert.True(result.Data);
        repository.Verify();
    }

    [Fact]
    public async Task DeleteAsync_ValidArguments_ReturnsSuccess()
    {
        // Arrange
        var repository = new Mock<IBookListingRepository>();
        repository.Setup(r => r.DeleteAsync(7)).ReturnsAsync(true).Verifiable(Times.Once);
        var service = new BookListingService(repository.Object);

        // Act
        var result = await service.DeleteAsync(7);

        // Assert
        Assert.True(result.Data);
        repository.Verify();
    }
}
