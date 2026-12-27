using System.ComponentModel.DataAnnotations;

namespace KutuphaneYonetim.DTOs
{
    public sealed record CategoryUpdateDto
    {
        [Required]
        public int Id { get; init; }

        [Required(ErrorMessage = "Kategori adı zorunludur.")]
        [StringLength(100)]
        public string Name { get; init; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; init; }
    }

}
