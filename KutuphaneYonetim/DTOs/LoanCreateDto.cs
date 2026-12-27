using System.ComponentModel.DataAnnotations;

namespace KutuphaneYonetim.DTOs
{
    public sealed record LoanCreateDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Kitap seçimi zorunludur.")]
        public int BookId { get; init; }

        [Range(1, int.MaxValue, ErrorMessage = "Üye seçimi zorunludur.")]
        public int MemberId { get; init; }

        [Range(1, 90, ErrorMessage = "Ödünç süresi 1-90 gün arasında olmalıdır.")]
        public int LoanDays { get; init; } = 14;
    }

}
