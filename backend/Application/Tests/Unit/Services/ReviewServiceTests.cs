using Application.DTOs;
using Application.Interfaces.Repositories;
using Application.Responses;
using Application.Services;
using Domain.Entities;
using Moq;
using Xunit;

namespace KitobX.UnitTests.Services;

public class ReviewServiceTests
{
    [Fact]
    public async Task PageAsync_ValidArguments_ReturnsRepositoryResult()
    {
        // Arrange
        var repository = new Mock<IReviewRepository>();
        var filter = new ReviewFilter();
        var page = new PaginationFilter();
        var ct = new CancellationToken(true);
        var expected = new PagedResponse<ReviewDto>([], 1, 10, 0);
        repository.Setup(r => r.PageAsync(filter, page, ct)).ReturnsAsync(expected).Verifiable(Times.Once);
        var service = new ReviewService(repository.Object);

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
        var repository = new Mock<IReviewRepository>();
        var filter = new ReviewFilter();
        repository.Setup(r => r.GetAllAsync(filter)).ReturnsAsync(new List<Review> { new Review { Id = 7 } }).Verifiable(Times.Once);
        var service = new ReviewService(repository.Object);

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
        var repository = new Mock<IReviewRepository>();
        repository.Setup(r => r.GetByIdAsync(7)).ReturnsAsync(new Review { Id = 7 }).Verifiable(Times.Once);
        var service = new ReviewService(repository.Object);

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
        var repository = new Mock<IReviewRepository>();
        var dto = new CreateReviewDto { BookId = 13 };
        repository.Setup(r => r.AddAsync(It.Is<Review>(x => x.BookId == dto.BookId &&
            x.UserId == (dto.UserId ?? "") &&
            x.Text == dto.Text &&
            x.Rating == dto.Rating))).ReturnsAsync(new Review { Id = 23 }).Verifiable(Times.Once);
        var service = new ReviewService(repository.Object);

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
        var repository = new Mock<IReviewRepository>();
        var dto = new CreateReviewDto { BookId = 13 };
        repository.Setup(r => r.UpdateAsync(It.Is<Review>(x => x.Id == 7 &&
            x.BookId == dto.BookId &&
            x.UserId == (dto.UserId ?? "") &&
            x.Text == dto.Text &&
            x.Rating == dto.Rating))).ReturnsAsync(true).Verifiable(Times.Once);
        var service = new ReviewService(repository.Object);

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
        var repository = new Mock<IReviewRepository>();
        repository.Setup(r => r.DeleteAsync(7)).ReturnsAsync(true).Verifiable(Times.Once);
        var service = new ReviewService(repository.Object);

        // Act
        var result = await service.DeleteAsync(7);

        // Assert
        Assert.True(result.Data);
        repository.Verify();
    }
}
