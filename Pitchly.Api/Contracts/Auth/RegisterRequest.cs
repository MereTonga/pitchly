using System.ComponentModel.DataAnnotations;

namespace Pitchly.Api.Contracts.Auth;

public record RegisterRequest(
    [Required(ErrorMessage = "Ad soyad zorunludur.")]
    [MaxLength(100, ErrorMessage = "Ad soyad en fazla 100 karakter olabilir.")]
    string FullName,

    [Required(ErrorMessage = "E-posta zorunludur.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi girin.")]
    [MaxLength(256, ErrorMessage = "E-posta en fazla 256 karakter olabilir.")]
    string Email,

    [Required(ErrorMessage = "Şifre zorunludur.")]
    string Password,

    bool IsFacilityOwner = false);