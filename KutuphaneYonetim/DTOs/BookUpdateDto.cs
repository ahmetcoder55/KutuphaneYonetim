using System.ComponentModel.DataAnnotations;

namespace KutuphaneYonetim.DTOs
{
    public sealed record BookUpdateDto
    {
        [Required]
        public int Id { get; init; }

        [Required(ErrorMessage = "Kitap adı zorunludur.")]
        [StringLength(200)]
        public string Title { get; init; } = string.Empty;

        [Required(ErrorMessage = "ISBN zorunludur.")]
        [StringLength(20)]
        public string ISBN { get; init; } = string.Empty;

        [Range(1000, 2100)]
        public int PublishedYear { get; init; }

        [Range(1, 500)]
        public int TotalCopies { get; init; } = 1;

        [Range(1, int.MaxValue)]
        public int AuthorId { get; init; }

        public List<int> CategoryIds { get; init; } = new();
    }

}
