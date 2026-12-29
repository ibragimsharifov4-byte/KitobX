using System.ComponentModel.DataAnnotations;
namespace Application.DTOs;

public record WatchInput([MaxLength(200)] string Term, [MaxLength(100)] string City,
    [Range(0, 10000000)] decimal? MaxPrice, string? SellerId, bool Paused);
public record OfferInput(int ListingId, [Range(0.01, 10000000)] decimal Amount, int? PreviousId);
