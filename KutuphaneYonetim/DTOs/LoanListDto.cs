using KutuphaneYonetim.Models;

namespace KutuphaneYonetim.DTOs
{
    public sealed record LoanListDto(
         int Id,
         int BookId,
         string BookTitle,
         int MemberId,
         string MemberName,
         DateTime LoanDate,
         DateTime DueDate,
         DateTime? ReturnDate,
         decimal LateFee,
         LoanStatus Status
     );
}
