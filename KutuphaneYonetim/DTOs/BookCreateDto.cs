using System.ComponentModel.DataAnnotations;

namespace KutuphaneYonetim.DTOs
{
    public sealed record BookCreateDto
    {
        [Required(ErrorMessage = "Kitap adı zorunludur.")]
        [StringLength(200)]
        public string Title { get; init; } = string.Empty;

        [Required(ErrorMessage = "ISBN zorunludur.")]
        [StringLength(20)]
        public string ISBN { get; init; } = string.Empty;

        [Range(1000, 2100, ErrorMessage = "Geçerli bir basım yılı girin.")]
        public int PublishedYear { get; init; } = DateTime.UtcNow.Year;

        [Range(1, 500, ErrorMessage = "Toplam kopya en az 1 olmalıdır.")]
        public int TotalCopies { get; init; } = 1;

        [Range(1, int.MaxValue, ErrorMessage = "Yazar seçimi zorunludur.")]
        public int AuthorId { get; init; }

        public List<int> CategoryIds { get; init; } = new();
    }

}
