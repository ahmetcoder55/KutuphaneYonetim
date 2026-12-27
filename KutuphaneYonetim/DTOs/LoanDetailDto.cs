using KutuphaneYonetim.Models;

namespace KutuphaneYonetim.DTOs
{
    public sealed record LoanDetailDto(
        int Id,
        int BookId,
        string BookTitle,
        string BookISBN,
        int MemberId,
        string MemberName,
        string MemberEmail,
        DateTime LoanDate,
        DateTime DueDate,
        DateTime? ReturnDate,
        decimal LateFee,
        LoanStatus Status,
        DateTime CreatedAt,
        DateTime? UpdatedAt
    );

}
