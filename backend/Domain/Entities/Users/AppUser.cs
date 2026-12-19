using Microsoft.AspNetCore.Identity;

namespace Domain.Entities;

public class AppUser : IdentityUser
{
    public DateTime? LastSeen { get; set; }
    public string FullName { get; set; } = "";
}
