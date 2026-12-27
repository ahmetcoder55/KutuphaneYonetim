namespace KutuphaneYonetim.DTOs
{
    public sealed record CategoryDetailDto(
        int Id,
        string Name,
        string? Description,
        int BookCount,
        DateTime CreatedAt,
        DateTime? UpdatedAt
    );

}
