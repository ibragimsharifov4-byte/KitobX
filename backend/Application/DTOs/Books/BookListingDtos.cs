using System.ComponentModel.DataAnnotations;
using Domain.Enums;
namespace Application.DTOs;

public class CreateBookListingDto : IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (Price < 0 || (Type is ListingType.Sale or ListingType.SaleAndExchange && Price <= 0) || (Type == ListingType.Free && Price != 0))
            yield return new ValidationResult("Проверь цену объявления", [nameof(Price)]);
    }

    public int BookId { get; set; }
    [MaxLength(500)]
    public string? UserId { get; set; }
    [Range(typeof(decimal), "0", "999999999999")]
    public decimal Price { get; set; }
    [MaxLength(120)]
    public string District { get; set; } = "";
    [MaxLength(80)]
    [Required]
    public string City { get; set; } = "";
    [MaxLength(30), RegularExpression(@"(?:[+]?[9]92[ ()-]*)?(?:[0-9][ ()-]*){9}")]
    public string Phone { get; set; } = "";
    [MaxLength(30), RegularExpression(@"(?:[+]?[9]92[ ()-]*)?(?:[0-9][ ()-]*){9}")]
    public string WhatsApp { get; set; } = "";
    [EnumDataType(typeof(BookCondition))]
    public BookCondition Condition { get; set; }
    [EnumDataType(typeof(ListingType))]
    public ListingType Type { get; set; }
    [EnumDataType(typeof(ListingStatus))]
    public ListingStatus Status { get; set; }
}

public class BookListingDto : CreateBookListingDto
{
    public BookDto? Book { get; set; }
    public List<string> Authors { get; set; } = [];
    public List<string> Photos { get; set; } = [];
    public int Id { get; set; }
    public int ViewsCount { get; set; }
    public int LikesCount { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class BookListingFilter : IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (MinPrice > MaxPrice) yield return new ValidationResult("Проверь диапазон цены");
    }
    public bool PublicOnly { get; set; }
    [Range(1, int.MaxValue)] public int? Id { get; set; }
    [Range(1, int.MaxValue)] public int? CategoryId { get; set; }
    [Range(1, int.MaxValue)] public int? GenreId { get; set; }
    [MaxLength(150)] public string? Language { get; set; }
    [MaxLength(150)] public string? District { get; set; }
    [MaxLength(250)] public string? Search { get; set; }
    [MaxLength(250)] public string? Title { get; set; }
    [MaxLength(150)] public string? Author { get; set; }
    [RegularExpression("^(date|low|high|popular|following|personal|history)$")] public string Sort { get; set; } = "date";
    [Range(1, int.MaxValue)]
    public int? BookId { get; set; }
    [MaxLength(500)]
    public string? UserId { get; set; }
    [Range(typeof(decimal), "0", "999999999999")]
    public decimal? MinPrice { get; set; }
    [Range(typeof(decimal), "0", "999999999999")]
    public decimal? MaxPrice { get; set; }
    [MaxLength(80)]
    public string? City { get; set; }
    [EnumDataType(typeof(BookCondition))]
    public BookCondition? Condition { get; set; }
    [EnumDataType(typeof(ListingType))]
    public ListingType? Type { get; set; }
    [EnumDataType(typeof(ListingStatus))]
    public ListingStatus? Status { get; set; }
}
