namespace KutuphaneYonetim.DTOs
{
    public sealed record BookDetailDto(
        int Id,
        string Title,
        string ISBN,
        int PublishedYear,
        int TotalCopies,
        int AvailableCopies,
        int AuthorId,
        string AuthorName,
        IReadOnlyList<int> CategoryIds,
        IReadOnlyList<string> CategoryNames,
        int ActiveLoanCount,
        DateTime CreatedAt,
        DateTime? UpdatedAt
    );

}
