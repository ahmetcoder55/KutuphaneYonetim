using AutoMapper;
using KutuphaneYonetim.Data;
using KutuphaneYonetim.DTOs;
using KutuphaneYonetim.Models;
using KutuphaneYonetim.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace KutuphaneYonetim.Services.Implementations
{
    public sealed class BookService : IBookService
    {
        private readonly LibraryDbContext _context;
        private readonly IMapper _mapper;

        public BookService(LibraryDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async  Task<int> CreateAsync(BookCreateDto dto)
        {
            var book = _mapper.Map<Book>(dto);
            book.AvailableCopies = dto.TotalCopies;

            var distinctCategoryIds = dto.CategoryIds.Distinct().ToList();
            foreach (var catId in distinctCategoryIds)
            {
                book.BookCategories.Add(new BookCategory { CategoryId = catId });
            }

            _context.Books.Add(book);
            await _context.SaveChangesAsync();
            return book.Id;
        }

        public async Task<IReadOnlyList<BookListDto>> GetAllAsync(string? search = null, int? categoryId = null)
        {
            var query = _context.Books
                .AsNoTracking()
                .Include(b => b.Author)
                .Include(b => b.BookCategories)
                    .ThenInclude(bc => bc.Category)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                query = query.Where(b =>
                    b.Title.ToLower().Contains(term) ||
                    b.ISBN.ToLower().Contains(term) ||
                    (b.Author.FirstName + " " + b.Author.LastName).ToLower().Contains(term));
            }

            if (categoryId.HasValue && categoryId.Value > 0)
            {
                query = query.Where(b => b.BookCategories.Any(bc => bc.CategoryId == categoryId.Value));
            }

            var books = await query.OrderBy(b => b.Title).ToListAsync();
            return _mapper.Map<List<BookListDto>>(books);
        }

        public async Task<BookDetailDto?> GetByIdAsync(int id)
        {
            var book = await _context.Books.AsNoTracking()
                .Include(b => b.Author)
                .Include(b => b.BookCategories)
                    .ThenInclude(bc => bc.Category)
                .Include(b => b.Loans).FirstOrDefaultAsync(x=>x.Id==id);
            if (book == null)
            {
                return null;
            }

            var returnDtos = _mapper.Map<BookDetailDto>(book);

            return returnDtos;
            
        }

        public async Task<BookUpdateDto?> GetForEditAsync(int id)
        {
            var book = await _context.Books.AsNoTracking().
                Include(c => c.BookCategories).
                FirstOrDefaultAsync(z=>z.Id==id);

            if (book == null)
            {
                return null;
            }

            return new BookUpdateDto
            {
                Id = book.Id,
                Title = book.Title,
                ISBN = book.ISBN,
                PublishedYear = book.PublishedYear,
                TotalCopies = book.TotalCopies,
                AuthorId = book.AuthorId,
                CategoryIds = book.BookCategories.Select(bc => bc.CategoryId).ToList()
            };
        }

        public async Task<bool> SoftDeleteAsync(int id)
        {
            var book = await _context.Books.FirstOrDefaultAsync(b => b.Id == id);
            if (book is null)
                return false;

            var hasActiveLoan = await _context.Loans
                .AnyAsync(l => l.BookId == id && l.Status != LoanStatus.Returned);

            if (hasActiveLoan)
                throw new InvalidOperationException("Aktif ödünç kaydı bulunan kitap silinemez.");

            book.IsDeleted = true;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateAsync(BookUpdateDto dto)
        {
            var book = await _context.Books
                .Include(b => b.BookCategories)
                .FirstOrDefaultAsync(b => b.Id == dto.Id);

            if (book is null)
                return false;

            var activeLoans = await _context.Loans
                .CountAsync(l => l.BookId == book.Id && l.Status != LoanStatus.Returned);

            var newAvailable = dto.TotalCopies - activeLoans;
            if (newAvailable < 0)
                throw new InvalidOperationException("Toplam kopya sayısı, aktif ödünçteki kitap sayısından az olamaz.");

            book.Title = dto.Title;
            book.ISBN = dto.ISBN;
            book.PublishedYear = dto.PublishedYear;
            book.TotalCopies = dto.TotalCopies;
            book.AvailableCopies = newAvailable;
            book.AuthorId = dto.AuthorId;

            var targetIds = dto.CategoryIds.Distinct().ToHashSet();
            var toRemove = book.BookCategories.Where(bc => !targetIds.Contains(bc.CategoryId)).ToList();
            foreach (var item in toRemove)
                book.BookCategories.Remove(item);

            var existingIds = book.BookCategories.Select(bc => bc.CategoryId).ToHashSet();
            foreach (var catId in targetIds.Where(id => !existingIds.Contains(id)))
                book.BookCategories.Add(new BookCategory { CategoryId = catId });

            await _context.SaveChangesAsync();
            return true;
        }
    }
}
