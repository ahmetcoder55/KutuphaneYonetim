namespace KutuphaneYonetim.DTOs
{
    public sealed record CategoryListDto(
        int Id,
        string Name,
        string? Description,
        int BookCount,
        DateTime CreatedAt
    );

}
