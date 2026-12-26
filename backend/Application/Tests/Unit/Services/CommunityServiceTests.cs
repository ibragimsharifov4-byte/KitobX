using Application.DTOs;
using Application.Interfaces.Repositories;
using Application.Responses;
using Application.Services;
using Moq;
using Xunit;

namespace KitobX.UnitTests.Services;

public class CommunityServiceTests
{
    [Fact]
    public async Task Visit_ValidArguments_CallsRepository()
    {
        // Arrange
        var repository = new Mock<ICommunityRepository>();
        var visitor = Guid.NewGuid();
        repository.Setup(r => r.Visit(visitor)).Returns(Task.CompletedTask).Verifiable(Times.Once);
        var service = new CommunityService(repository.Object);

        // Act
        await service.Visit(visitor);

        // Assert
        repository.Verify();
    }

    [Fact]
    public async Task Me_ValidArguments_ReturnsRepositoryResult()
    {
        // Arrange
        var repository = new Mock<ICommunityRepository>();
        var expected = ApiResponse<object>.Ok(new object());
        repository.Setup(r => r.Me()).ReturnsAsync(expected).Verifiable(Times.Once);
        var service = new CommunityService(repository.Object);

        // Act
        var result = await service.Me();

        // Assert
        Assert.Same(expected, result);
        repository.Verify();
    }

    [Fact]
    public async Task Edit_ValidArguments_ReturnsRepositoryResult()
    {
        // Arrange
        var repository = new Mock<ICommunityRepository>();
        var expected = ApiResponse<bool>.Ok(true);
        repository.Setup(r => r.Edit(new ProfileDto("Ali", "City", "", ""))).ReturnsAsync(expected).Verifiable(Times.Once);
        var service = new CommunityService(repository.Object);

        // Act
        var result = await service.Edit(new ProfileDto("Ali", "City", "", ""));

        // Assert
        Assert.Same(expected, result);
        repository.Verify();
    }

    [Fact]
    public async Task Reader_ValidArguments_ReturnsRepositoryResult()
    {
        // Arrange
        var repository = new Mock<ICommunityRepository>();
        var expected = ApiResponse<object>.Ok(new object());
        repository.Setup(r => r.Reader("reader")).ReturnsAsync(expected).Verifiable(Times.Once);
        var service = new CommunityService(repository.Object);

        // Act
        var result = await service.Reader("reader");

        // Assert
        Assert.Same(expected, result);
        repository.Verify();
    }

    [Fact]
    public async Task Wish_ValidArguments_ReturnsRepositoryResult()
    {
        // Arrange
        var repository = new Mock<ICommunityRepository>();
        var expected = ApiResponse<bool>.Ok(true);
        repository.Setup(r => r.Wish(new WishDto("Book"))).ReturnsAsync(expected).Verifiable(Times.Once);
        var service = new CommunityService(repository.Object);

        // Act
        var result = await service.Wish(new WishDto("Book"));

        // Assert
        Assert.Same(expected, result);
        repository.Verify();
    }

    [Fact]
    public async Task Remove_ValidArguments_ReturnsRepositoryResult()
    {
        // Arrange
        var repository = new Mock<ICommunityRepository>();
        var expected = ApiResponse<bool>.Ok(true);
        repository.Setup(r => r.Remove(7)).ReturnsAsync(expected).Verifiable(Times.Once);
        var service = new CommunityService(repository.Object);

        // Act
        var result = await service.Remove(7);

        // Assert
        Assert.Same(expected, result);
        repository.Verify();
    }

    [Fact]
    public async Task Activity_ValidArguments_ReturnsRepositoryResult()
    {
        // Arrange
        var repository = new Mock<ICommunityRepository>();
        var expected = ApiResponse<object>.Ok(new object());
        repository.Setup(r => r.Activity()).ReturnsAsync(expected).Verifiable(Times.Once);
        var service = new CommunityService(repository.Object);

        // Act
        var result = await service.Activity();

        // Assert
        Assert.Same(expected, result);
        repository.Verify();
    }

    [Fact]
    public async Task Seen_ValidArguments_ReturnsRepositoryResult()
    {
        // Arrange
        var repository = new Mock<ICommunityRepository>();
        var expected = ApiResponse<bool>.Ok(true);
        repository.Setup(r => r.Seen(7)).ReturnsAsync(expected).Verifiable(Times.Once);
        var service = new CommunityService(repository.Object);

        // Act
        var result = await service.Seen(7);

        // Assert
        Assert.Same(expected, result);
        repository.Verify();
    }

    [Fact]
    public async Task Read_ValidArguments_ReturnsRepositoryResult()
    {
        // Arrange
        var repository = new Mock<ICommunityRepository>();
        var expected = ApiResponse<bool>.Ok(true);
        repository.Setup(r => r.Read(7, 17)).ReturnsAsync(expected).Verifiable(Times.Once);
        var service = new CommunityService(repository.Object);

        // Act
        var result = await service.Read(7, 17);

        // Assert
        Assert.Same(expected, result);
        repository.Verify();
    }

    [Fact]
    public async Task Dashboard_ValidArguments_ReturnsRepositoryResult()
    {
        // Arrange
        var repository = new Mock<ICommunityRepository>();
        var page = new PaginationFilter();
        var ct = new CancellationToken(true);
        var expected = ApiResponse<object>.Ok(new object());
        repository.Setup(r => r.Dashboard(page, ct, "query")).ReturnsAsync(expected).Verifiable(Times.Once);
        var service = new CommunityService(repository.Object);

        // Act
        var result = await service.Dashboard(page, ct, "query");

        // Assert
        Assert.Same(expected, result);
        repository.Verify();
    }

    [Fact]
    public async Task Warn_ValidArguments_ReturnsRepositoryResult()
    {
        // Arrange
        var repository = new Mock<ICommunityRepository>();
        var expected = ApiResponse<bool>.Ok(true);
        repository.Setup(r => r.Warn("reader", new WarningDto("Check"))).ReturnsAsync(expected).Verifiable(Times.Once);
        var service = new CommunityService(repository.Object);

        // Act
        var result = await service.Warn("reader", new WarningDto("Check"));

        // Assert
        Assert.Same(expected, result);
        repository.Verify();
    }

    [Fact]
    public async Task Lock_ValidArguments_ReturnsRepositoryResult()
    {
        // Arrange
        var repository = new Mock<ICommunityRepository>();
        var expected = ApiResponse<bool>.Ok(true);
        repository.Setup(r => r.Lock("reader", true)).ReturnsAsync(expected).Verifiable(Times.Once);
        var service = new CommunityService(repository.Object);

        // Act
        var result = await service.Lock("reader", true);

        // Assert
        Assert.Same(expected, result);
        repository.Verify();
    }

    [Fact]
    public async Task Resolve_ValidArguments_ReturnsRepositoryResult()
    {
        // Arrange
        var repository = new Mock<ICommunityRepository>();
        var expected = ApiResponse<bool>.Ok(true);
        repository.Setup(r => r.Resolve(7)).ReturnsAsync(expected).Verifiable(Times.Once);
        var service = new CommunityService(repository.Object);

        // Act
        var result = await service.Resolve(7);

        // Assert
        Assert.Same(expected, result);
        repository.Verify();
    }

    [Fact]
    public async Task Close_ValidArguments_ReturnsRepositoryResult()
    {
        // Arrange
        var repository = new Mock<ICommunityRepository>();
        var expected = ApiResponse<bool>.Ok(true);
        repository.Setup(r => r.Close(7)).ReturnsAsync(expected).Verifiable(Times.Once);
        var service = new CommunityService(repository.Object);

        // Act
        var result = await service.Close(7);

        // Assert
        Assert.Same(expected, result);
        repository.Verify();
    }
}
