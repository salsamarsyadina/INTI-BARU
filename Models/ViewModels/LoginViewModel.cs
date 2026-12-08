using System.ComponentModel.DataAnnotations;

namespace Inti.Models.ViewModels;

public class LoginViewModel
{
    [Required(ErrorMessage = "Username wajib diisi")]
    [Display(Name = "Username")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Kata sandi wajib diisi")]
    [DataType(DataType.Password)]
    [Display(Name = "Kata Sandi")]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Ingat Saya")]
    public bool RememberMe { get; set; }

    public string? ReturnUrl { get; set; }
}

