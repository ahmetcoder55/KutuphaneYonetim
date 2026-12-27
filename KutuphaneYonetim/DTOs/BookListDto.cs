namespace KutuphaneYonetim.DTOs
{
    public sealed record BookListDto(
        int Id,
        string Title,
        string ISBN,
        int PublishedYear,
        int AuthorId,
        string AuthorName,
        IReadOnlyList<string> Categories,
        int TotalCopies,
        int AvailableCopies
    );

}
