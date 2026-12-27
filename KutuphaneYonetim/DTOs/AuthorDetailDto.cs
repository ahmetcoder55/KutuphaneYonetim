namespace KutuphaneYonetim.DTOs
{
    public sealed record AuthorDetailDto(
        int Id,
        string FirstName,
        string LastName,
        string? Biography,
        int BookCount,
        DateTime CreatedAt,
        DateTime? UpdatedAt
    );

}
