using Application.DTOs;
using Application.Interfaces.Repositories;
using Application.Services;
using Domain.Entities;
using Moq;
using Xunit;

namespace KitobX.UnitTests.Services;

public class PromotionPlanServiceTests
{
    [Fact]
    public async Task GetAllAsync_ValidArguments_ReturnsMappedItems()
    {
        // Arrange
        var repository = new Mock<IPromotionPlanRepository>();
        var filter = new PromotionPlanFilter();
        repository.Setup(r => r.GetAllAsync(filter)).ReturnsAsync(new List<PromotionPlan> { new PromotionPlan { Id = 7 } }).Verifiable(Times.Once);
        var service = new PromotionPlanService(repository.Object);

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
        var repository = new Mock<IPromotionPlanRepository>();
        repository.Setup(r => r.GetByIdAsync(7)).ReturnsAsync(new PromotionPlan { Id = 7 }).Verifiable(Times.Once);
        var service = new PromotionPlanService(repository.Object);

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
        var repository = new Mock<IPromotionPlanRepository>();
        var dto = new CreatePromotionPlanDto { Name = "Sample" };
        repository.Setup(r => r.AddAsync(It.Is<PromotionPlan>(x => x.Name == dto.Name &&
            x.Price == dto.Price &&
            x.DurationDays == dto.DurationDays))).ReturnsAsync(new PromotionPlan { Id = 23 }).Verifiable(Times.Once);
        var service = new PromotionPlanService(repository.Object);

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
        var repository = new Mock<IPromotionPlanRepository>();
        var dto = new CreatePromotionPlanDto { Name = "Sample" };
        repository.Setup(r => r.UpdateAsync(It.Is<PromotionPlan>(x => x.Id == 7 &&
            x.Name == dto.Name &&
            x.Price == dto.Price &&
            x.DurationDays == dto.DurationDays))).ReturnsAsync(true).Verifiable(Times.Once);
        var service = new PromotionPlanService(repository.Object);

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
        var repository = new Mock<IPromotionPlanRepository>();
        repository.Setup(r => r.DeleteAsync(7)).ReturnsAsync(true).Verifiable(Times.Once);
        var service = new PromotionPlanService(repository.Object);

        // Act
        var result = await service.DeleteAsync(7);

        // Assert
        Assert.True(result.Data);
        repository.Verify();
    }
}
