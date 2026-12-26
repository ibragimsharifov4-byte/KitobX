using Application.DTOs;
using Application.Interfaces.Repositories;
using Application.Services;
using Domain.Entities;
using Moq;
using Xunit;

namespace KitobX.UnitTests.Services;

public class ExchangeRequestServiceTests
{
    [Fact]
    public async Task GetNoticesAsync_ValidArguments_ReturnsRepositoryResult()
    {
        // Arrange
        var repository = new Mock<IExchangeRequestRepository>();
        var expected = new List<ExchangeNoticeDto>();
        repository.Setup(r => r.GetNoticesAsync()).ReturnsAsync(expected).Verifiable(Times.Once);
        var service = new ExchangeRequestService(repository.Object);

        // Act
        var result = await service.GetNoticesAsync();

        // Assert
        Assert.Same(expected, result.Data);
        repository.Verify();
    }

    [Fact]
    public async Task GetAllAsync_ValidArguments_ReturnsMappedItems()
    {
        // Arrange
        var repository = new Mock<IExchangeRequestRepository>();
        var filter = new ExchangeRequestFilter();
        repository.Setup(r => r.GetAllAsync(filter)).ReturnsAsync(new List<ExchangeRequest> { new ExchangeRequest { Id = 7 } }).Verifiable(Times.Once);
        var service = new ExchangeRequestService(repository.Object);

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
        var repository = new Mock<IExchangeRequestRepository>();
        repository.Setup(r => r.GetByIdAsync(7)).ReturnsAsync(new ExchangeRequest { Id = 7 }).Verifiable(Times.Once);
        var service = new ExchangeRequestService(repository.Object);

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
        var repository = new Mock<IExchangeRequestRepository>();
        var dto = new CreateExchangeRequestDto { BookListingId = 13 };
        repository.Setup(r => r.AddAsync(It.Is<ExchangeRequest>(x => x.BookListingId == dto.BookListingId &&
            x.RequesterId == (dto.RequesterId ?? "") &&
            x.Comment == dto.Comment &&
            x.Status == dto.Status))).ReturnsAsync(new ExchangeRequest { Id = 23 }).Verifiable(Times.Once);
        var service = new ExchangeRequestService(repository.Object);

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
        var repository = new Mock<IExchangeRequestRepository>();
        var dto = new CreateExchangeRequestDto { BookListingId = 13 };
        repository.Setup(r => r.UpdateAsync(It.Is<ExchangeRequest>(x => x.Id == 7 &&
            x.BookListingId == dto.BookListingId &&
            x.RequesterId == (dto.RequesterId ?? "") &&
            x.Comment == dto.Comment &&
            x.Status == dto.Status))).ReturnsAsync(true).Verifiable(Times.Once);
        var service = new ExchangeRequestService(repository.Object);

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
        var repository = new Mock<IExchangeRequestRepository>();
        repository.Setup(r => r.DeleteAsync(7)).ReturnsAsync(true).Verifiable(Times.Once);
        var service = new ExchangeRequestService(repository.Object);

        // Act
        var result = await service.DeleteAsync(7);

        // Assert
        Assert.True(result.Data);
        repository.Verify();
    }
}
