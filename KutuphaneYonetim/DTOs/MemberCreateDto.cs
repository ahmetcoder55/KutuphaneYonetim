using System.ComponentModel.DataAnnotations;

namespace KutuphaneYonetim.DTOs
{
    public sealed record MemberCreateDto
    {
        [Required(ErrorMessage = "Ad soyad zorunludur.")]
        [StringLength(150)]
        public string FullName { get; init; } = string.Empty;

        [Required(ErrorMessage = "E-posta zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta girin.")]
        [StringLength(150)]
        public string Email { get; init; } = string.Empty;

        [Phone(ErrorMessage = "Geçerli bir telefon numarası girin.")]
        [StringLength(30)]
        public string? Phone { get; init; }

        public bool IsActive { get; init; } = true;
    }

}
