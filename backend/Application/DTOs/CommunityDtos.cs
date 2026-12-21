using Domain.Enums;
namespace Application.DTOs;

public record ProfileDto(string Name, string City, string Bio, string AvatarUrl);
public record WishDto(string Title);
public record WarningDto(string Text);
