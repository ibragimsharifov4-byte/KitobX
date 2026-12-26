using Application.DTOs;
using Application.Interfaces.Repositories;
using Application.Responses;
using Application.Services;
using Moq;
using Xunit;

namespace KitobX.UnitTests.Services;

public class HandoverServiceTests
{
    [Fact]
    public async Task History_ValidArguments_ReturnsRepositoryResult()
    {
        // Arrange
        var repository = new Mock<IHandoverRepository>();
        var page = new PaginationFilter();
        var ct = new CancellationToken(true);
        var expected = ApiResponse<object>.Ok(new object());
        repository.Setup(r => r.History(page, ct, 11)).ReturnsAsync(expected).Verifiable(Times.Once);
        var service = new HandoverService(repository.Object);

        // Act
        var result = await service.History(page, ct, 11);

        // Assert
        Assert.Same(expected, result);
        repository.Verify();
    }

    [Fact]
    public async Task Start_ValidArguments_ReturnsRepositoryResult()
    {
        // Arrange
        var repository = new Mock<IHandoverRepository>();
        var expected = ApiResponse<int>.Ok(21);
        repository.Setup(r => r.Start(new StartDto(3, 4, Domain.Enums.ListingType.Sale))).ReturnsAsync(expected).Verifiable(Times.Once);
        var service = new HandoverService(repository.Object);

        // Act
        var result = await service.Start(new StartDto(3, 4, Domain.Enums.ListingType.Sale));

        // Assert
        Assert.Same(expected, result);
        repository.Verify();
    }

    [Fact]
    public async Task Reply_ValidArguments_ReturnsRepositoryResult()
    {
        // Arrange
        var repository = new Mock<IHandoverRepository>();
        var expected = ApiResponse<bool>.Ok(true);
        repository.Setup(r => r.Reply(7, true, 11)).ReturnsAsync(expected).Verifiable(Times.Once);
        var service = new HandoverService(repository.Object);

        // Act
        var result = await service.Reply(7, true, 11);

        // Assert
        Assert.Same(expected, result);
        repository.Verify();
    }

    [Fact]
    public async Task Review_ValidArguments_ReturnsRepositoryResult()
    {
        // Arrange
        var repository = new Mock<IHandoverRepository>();
        var expected = ApiResponse<bool>.Ok(true);
        repository.Setup(r => r.Review(7, new RatingDto(5, "Good"))).ReturnsAsync(expected).Verifiable(Times.Once);
        var service = new HandoverService(repository.Object);

        // Act
        var result = await service.Review(7, new RatingDto(5, "Good"));

        // Assert
        Assert.Same(expected, result);
        repository.Verify();
    }
}
