using System.ComponentModel.DataAnnotations;

namespace NetStarter.Api.ViewModels.Admin;

public class AdminLoginViewModel
{
    [Required(ErrorMessage = "E-posta adresi gereklidir.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
    public string Email { get; set; } = default!;

    [Required(ErrorMessage = "Şifre gereklidir.")]
    public string Password { get; set; } = default!;
}
