using Application.DTOs;
using Application.Interfaces.Repositories;
using Application.Services;
using Domain.Entities;
using Moq;
using Xunit;

namespace KitobX.UnitTests.Services;

public class PromotionServiceTests
{
    [Fact]
    public async Task GetAllAsync_ValidArguments_ReturnsMappedItems()
    {
        // Arrange
        var repository = new Mock<IPromotionRepository>();
        var filter = new PromotionFilter();
        repository.Setup(r => r.GetAllAsync(filter)).ReturnsAsync(new List<Promotion> { new Promotion { Id = 7 } }).Verifiable(Times.Once);
        var service = new PromotionService(repository.Object);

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
        var repository = new Mock<IPromotionRepository>();
        repository.Setup(r => r.GetByIdAsync(7)).ReturnsAsync(new Promotion { Id = 7 }).Verifiable(Times.Once);
        var service = new PromotionService(repository.Object);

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
        var repository = new Mock<IPromotionRepository>();
        var dto = new CreatePromotionDto { BookListingId = 13 };
        repository.Setup(r => r.AddAsync(It.Is<Promotion>(x => x.BookListingId == dto.BookListingId &&
            x.PromotionPlanId == dto.PromotionPlanId &&
            x.Status == dto.Status))).ReturnsAsync(new Promotion { Id = 23 }).Verifiable(Times.Once);
        var service = new PromotionService(repository.Object);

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
        var repository = new Mock<IPromotionRepository>();
        var dto = new CreatePromotionDto { BookListingId = 13 };
        repository.Setup(r => r.UpdateAsync(It.Is<Promotion>(x => x.Id == 7 &&
            x.BookListingId == dto.BookListingId &&
            x.PromotionPlanId == dto.PromotionPlanId &&
            x.Status == dto.Status))).ReturnsAsync(true).Verifiable(Times.Once);
        var service = new PromotionService(repository.Object);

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
        var repository = new Mock<IPromotionRepository>();
        repository.Setup(r => r.DeleteAsync(7)).ReturnsAsync(true).Verifiable(Times.Once);
        var service = new PromotionService(repository.Object);

        // Act
        var result = await service.DeleteAsync(7);

        // Assert
        Assert.True(result.Data);
        repository.Verify();
    }
}
