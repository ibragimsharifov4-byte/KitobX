using Application.DTOs;
using Application.Responses;
using Infrastructure.Services;
using System.ComponentModel.DataAnnotations;

public class ContractTests
{
    [Fact]
    public void PasswordVersionChangesWithStamp()
    {
        Assert.NotEqual(AuthService.PasswordVersion("before"), AuthService.PasswordVersion("after"));
    }

    [Fact]
    public void RecoveryRequiresEmail()
    {
        Assert.False(Valid(new ForgotPasswordDto { Email = "invalid" }));
    }

    static bool Valid(object dto) => Validator.TryValidateObject(dto, new ValidationContext(dto), [], true);

    [Theory]
    [InlineData(0, 0, false)]
    [InlineData(0, 1, true)]
    [InlineData(1, -1, false)]
    [InlineData(2, 10, false)]
    [InlineData(2, 0, true)]
    [InlineData(3, 0, false)]
    [InlineData(99, 50, false)]
    public void ListingRules(int type, int price, bool accepted)
    {
        Assert.Equal(accepted, Valid(new CreateBookListingDto { BookId = 1, Type = (Domain.Enums.ListingType)type,
            City = "Dushanbe", Price = price, Phone = "+992 900 00 00 00" }));
    }

    [Fact]
    public void RejectInvalidInput()
    {
        Assert.False(Valid(new CreateBookDto { Title = " ", GenreId = 1, CategoryId = 1 }));
        Assert.False(Valid(new CreateBookDto { Title = "Book", Year = 4000, GenreId = 1, CategoryId = 1 }));
        Assert.False(Valid(new CreateMessageDto { ConversationId = 1, Text = " " }));
        Assert.False(Valid(new PaginationFilter { PageSize = 101 }));
        Assert.False(Valid(new CreateBookListingDto { City = "City", Price = 1, Phone = "123" }));
        Assert.False(ImageLink.Valid("/uploads/../file.jpg"));
    }

    [Fact]
    public async Task RejectTruncatedPhoto()
    {
        using var stream = new MemoryStream(new byte[] { 255,216,255,0,0,0,0,0,0,0,0,0 });
        Assert.Null(await MediaService.Extension(stream));
    }
}
