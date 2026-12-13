using System.ComponentModel.DataAnnotations;

namespace BookBorrow.Model.Requests;

public class RegisterRequest
{
    [Required(ErrorMessage = "Ime je obavezno.")]
    [MaxLength(100, ErrorMessage = "Ime može imati najviše 100 znakova.")]
    public string FirstName { get; set; } = null!;

    [Required(ErrorMessage = "Prezime je obavezno.")]
    [MaxLength(100, ErrorMessage = "Prezime može imati najviše 100 znakova.")]
    public string LastName { get; set; } = null!;

    [Required(ErrorMessage = "Korisničko ime je obavezno.")]
    [MinLength(3, ErrorMessage = "Korisničko ime mora imati najmanje 3 znaka.")]
    [MaxLength(50, ErrorMessage = "Korisničko ime može imati najviše 50 znakova.")]
    public string Username { get; set; } = null!;

    [Required(ErrorMessage = "E-mail je obavezan.")]
    [EmailAddress(ErrorMessage = "E-mail adresa nije ispravna.")]
    [MaxLength(150, ErrorMessage = "E-mail može imati najviše 150 znakova.")]
    public string Email { get; set; } = null!;

    [Phone(ErrorMessage = "Broj telefona nije ispravan.")]
    [MaxLength(30, ErrorMessage = "Broj telefona može imati najviše 30 znakova.")]
    public string? PhoneNumber { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Grad je obavezan.")]
    public int CityId { get; set; }

    [Required(ErrorMessage = "Lozinka je obavezna.")]
    [MinLength(6, ErrorMessage = "Lozinka mora imati najmanje 6 znakova.")]
    [MaxLength(100, ErrorMessage = "Lozinka može imati najviše 100 znakova.")]
    public string Password { get; set; } = null!;

    [Compare(nameof(Password), ErrorMessage = "Lozinke se ne podudaraju.")]
    public string PasswordConfirmation { get; set; } = null!;
}

public class LoginRequest
{
    [Required(ErrorMessage = "Korisničko ime je obavezno.")]
    public string Username { get; set; } = null!;

    [Required(ErrorMessage = "Lozinka je obavezna.")]
    public string Password { get; set; } = null!;
}

public class ChangePasswordRequest
{
    [Required(ErrorMessage = "Trenutna lozinka je obavezna.")]
    public string CurrentPassword { get; set; } = null!;

    [Required(ErrorMessage = "Nova lozinka je obavezna.")]
    [MinLength(6, ErrorMessage = "Lozinka mora imati najmanje 6 znakova.")]
    [MaxLength(100, ErrorMessage = "Lozinka može imati najviše 100 znakova.")]
    public string NewPassword { get; set; } = null!;

    [Compare(nameof(NewPassword), ErrorMessage = "Lozinke se ne podudaraju.")]
    public string NewPasswordConfirmation { get; set; } = null!;
}

public class ForgotPasswordRequest
{
    [Required(ErrorMessage = "E-mail je obavezan.")]
    [EmailAddress(ErrorMessage = "E-mail adresa nije ispravna.")]
    public string Email { get; set; } = null!;
}

public class ResetPasswordRequest
{
    [Required(ErrorMessage = "Kod za reset lozinke je obavezan.")]
    public string Token { get; set; } = null!;

    [Required(ErrorMessage = "Nova lozinka je obavezna.")]
    [MinLength(6, ErrorMessage = "Lozinka mora imati najmanje 6 znakova.")]
    [MaxLength(100, ErrorMessage = "Lozinka može imati najviše 100 znakova.")]
    public string NewPassword { get; set; } = null!;

    [Compare(nameof(NewPassword), ErrorMessage = "Lozinke se ne podudaraju.")]
    public string NewPasswordConfirmation { get; set; } = null!;
}
