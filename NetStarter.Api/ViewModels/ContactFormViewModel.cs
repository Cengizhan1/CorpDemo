using System.ComponentModel.DataAnnotations;

namespace NetStarter.Api.ViewModels;

public class ContactFormViewModel
{
    [Required]
    public string Name { get; set; } = default!;

    [Required, EmailAddress]
    public string Email { get; set; } = default!;

    public string? Subject { get; set; }

    [Required]
    public string Message { get; set; } = default!;
}
