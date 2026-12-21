using System.Text.RegularExpressions;
namespace Application.DTOs;

public static class ImageLink
{
    public static bool Valid(string url) => !string.IsNullOrWhiteSpace(url) && (
        Regex.IsMatch(url, @"^/uploads/[a-zA-Z0-9_-]+[.](jpg|jpeg|png|webp)\z", RegexOptions.IgnoreCase) ||
        (Uri.TryCreate(url, UriKind.Absolute, out var address) && address.Scheme == "https" &&
         address.Host is "books.google.com" or "books.googleusercontent.com" && address.UserInfo == ""));
}
