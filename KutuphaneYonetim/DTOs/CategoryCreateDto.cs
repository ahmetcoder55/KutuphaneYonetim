using System.ComponentModel.DataAnnotations;

namespace KutuphaneYonetim.DTOs
{
    public sealed record CategoryCreateDto
    {
        [Required(ErrorMessage = "Kategori adı zorunludur.")]
        [StringLength(100)]
        public string Name { get; init; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; init; }
    }

}
