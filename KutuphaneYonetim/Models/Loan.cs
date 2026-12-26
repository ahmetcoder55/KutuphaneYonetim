namespace KutuphaneYonetim.Models
{
    public class Loan : BaseEntity
    {
        public int BookId { get; set; }
        public Book Book { get; set; } = null!;

        public int MemberId { get; set; }
        public Member Member { get; set; } = null!;

        public DateTime LoanDate { get; set; } = DateTime.UtcNow;
        public DateTime DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public decimal LateFee { get; set; }
        public LoanStatus Status { get; set; } = LoanStatus.Active;
    }
}
