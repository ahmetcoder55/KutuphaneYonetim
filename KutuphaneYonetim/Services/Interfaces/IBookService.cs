using KutuphaneYonetim.DTOs;

namespace KutuphaneYonetim.Services.Interfaces
{
    public interface IBookService
    {
        Task<IReadOnlyList<BookListDto>> GetAllAsync(string? search = null, int? categoryId = null);
        Task<BookDetailDto?> GetByIdAsync(int id);
        Task<BookUpdateDto?> GetForEditAsync(int id);
        Task<int> CreateAsync(BookCreateDto dto);
        Task<bool> UpdateAsync(BookUpdateDto dto);
        Task<bool> SoftDeleteAsync(int id);
    }
}
