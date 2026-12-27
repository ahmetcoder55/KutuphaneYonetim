namespace KutuphaneYonetim.DTOs
{
    public sealed record AuthorListDto(
        int Id,
        string FullName,
        string? Biography,
        int BookCount,
        DateTime CreatedAt
    );

}
