using Application.DTOs;
using Application.Interfaces.Repositories;
using Application.Services;
using Domain.Entities;
using Moq;
using Xunit;

namespace KitobX.UnitTests.Services;

public class UserAddressServiceTests
{
    [Fact]
    public async Task GetAllAsync_ValidArguments_ReturnsMappedItems()
    {
        // Arrange
        var repository = new Mock<IUserAddressRepository>();
        var filter = new UserAddressFilter();
        repository.Setup(r => r.GetAllAsync(filter)).ReturnsAsync(new List<UserAddress> { new UserAddress { Id = 7 } }).Verifiable(Times.Once);
        var service = new UserAddressService(repository.Object);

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
        var repository = new Mock<IUserAddressRepository>();
        repository.Setup(r => r.GetByIdAsync(7)).ReturnsAsync(new UserAddress { Id = 7 }).Verifiable(Times.Once);
        var service = new UserAddressService(repository.Object);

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
        var repository = new Mock<IUserAddressRepository>();
        var dto = new CreateUserAddressDto { UserId = "Sample" };
        repository.Setup(r => r.AddAsync(It.Is<UserAddress>(x => x.UserId == (dto.UserId ?? "") &&
            x.City == dto.City &&
            x.Street == dto.Street &&
            x.House == dto.House))).ReturnsAsync(new UserAddress { Id = 23 }).Verifiable(Times.Once);
        var service = new UserAddressService(repository.Object);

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
        var repository = new Mock<IUserAddressRepository>();
        var dto = new CreateUserAddressDto { UserId = "Sample" };
        repository.Setup(r => r.UpdateAsync(It.Is<UserAddress>(x => x.Id == 7 &&
            x.UserId == (dto.UserId ?? "") &&
            x.City == dto.City &&
            x.Street == dto.Street &&
            x.House == dto.House))).ReturnsAsync(true).Verifiable(Times.Once);
        var service = new UserAddressService(repository.Object);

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
        var repository = new Mock<IUserAddressRepository>();
        repository.Setup(r => r.DeleteAsync(7)).ReturnsAsync(true).Verifiable(Times.Once);
        var service = new UserAddressService(repository.Object);

        // Act
        var result = await service.DeleteAsync(7);

        // Assert
        Assert.True(result.Data);
        repository.Verify();
    }
}
