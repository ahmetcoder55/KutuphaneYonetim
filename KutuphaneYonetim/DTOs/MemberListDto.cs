namespace KutuphaneYonetim.DTOs
{
    public sealed record MemberListDto(
        int Id,
        string FullName,
        string Email,
        string? Phone,
        bool IsActive,
        int ActiveLoanCount,
        DateTime CreatedAt
    );

}
