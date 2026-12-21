using Domain.Enums;
namespace Application.DTOs;

public record StartDto(int ListingId, int ConversationId, ListingType Kind);
public record RatingDto(int Score, string Comment);
