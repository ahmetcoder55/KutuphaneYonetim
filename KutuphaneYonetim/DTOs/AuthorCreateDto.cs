using System.ComponentModel.DataAnnotations;

namespace KutuphaneYonetim.DTOs
{
    public sealed record AuthorCreateDto
    {
        [Required(ErrorMessage = "Ad zorunludur.")]
        [StringLength(100, ErrorMessage = "Ad en fazla 100 karakter olabilir.")]
        public string FirstName { get; init; } = string.Empty;

        [Required(ErrorMessage = "Soyad zorunludur.")]
        [StringLength(100, ErrorMessage = "Soyad en fazla 100 karakter olabilir.")]
        public string LastName { get; init; } = string.Empty;

        [StringLength(2000, ErrorMessage = "Biyografi en fazla 2000 karakter olabilir.")]
        public string? Biography { get; init; }
    }

}
