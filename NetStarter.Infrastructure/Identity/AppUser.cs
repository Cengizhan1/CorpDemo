using Microsoft.AspNetCore.Identity;

namespace NetStarter.Infrastructure.Identity;

public class AppUser : IdentityUser
{
    public string FirstName { get; set; } = default!;
    public string LastName { get; set; } = default!;
    public DateTime CreatedDate { get; set; }
    public bool IsActive { get; set; } = true;
}
