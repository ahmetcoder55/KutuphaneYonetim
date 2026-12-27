namespace KutuphaneYonetim.DTOs
{
    public sealed record MemberDetailDto(
        int Id,
        string FullName,
        string Email,
        string? Phone,
        bool IsActive,
        int TotalLoanCount,
        int ActiveLoanCount,
        decimal TotalLateFees,
        DateTime CreatedAt,
        DateTime? UpdatedAt
    );

}
