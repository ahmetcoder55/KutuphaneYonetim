using System.ComponentModel.DataAnnotations;

namespace KutuphaneYonetim.DTOs
{
    public sealed record MemberUpdateDto
    {
        [Required]
        public int Id { get; init; }

        [Required(ErrorMessage = "Ad soyad zorunludur.")]
        [StringLength(150)]
        public string FullName { get; init; } = string.Empty;

        [Required(ErrorMessage = "E-posta zorunludur.")]
        [EmailAddress]
        [StringLength(150)]
        public string Email { get; init; } = string.Empty;

        [Phone]
        [StringLength(30)]
        public string? Phone { get; init; }

        public bool IsActive { get; init; } = true;
    }

}
