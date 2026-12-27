using System.ComponentModel.DataAnnotations;

namespace KutuphaneYonetim.DTOs
{
    public sealed record AuthorUpdateDto
    {
        [Required]
        public int Id { get; init; }

        [Required(ErrorMessage = "Ad zorunludur.")]
        [StringLength(100)]
        public string FirstName { get; init; } = string.Empty;

        [Required(ErrorMessage = "Soyad zorunludur.")]
        [StringLength(100)]
        public string LastName { get; init; } = string.Empty;

        [StringLength(2000)]
        public string? Biography { get; init; }
    }

}
