using AutoMapper;
using KutuphaneYonetim.DTOs;
using KutuphaneYonetim.Models;

namespace KutuphaneYonetim.Mappings
{
    public class LibraryProfile:Profile
    {
        public LibraryProfile()
        {
            // Author
            CreateMap<AuthorCreateDto, Author>();
            CreateMap<AuthorUpdateDto, Author>();
            CreateMap<Author, AuthorListDto>()
                .ConstructUsing(src => new AuthorListDto(
                    src.Id,
                    $"{src.FirstName} {src.LastName}".Trim(),
                    src.Biography,
                    src.Books.Count,
                    src.CreatedAt
                ));
            CreateMap<Author, AuthorDetailDto>()
                .ConstructUsing(src => new AuthorDetailDto(
                    src.Id,
                    src.FirstName,
                    src.LastName,
                    src.Biography,
                    src.Books.Count,
                    src.CreatedAt,
                    src.UpdatedAt
                ));

            // Category
            CreateMap<CategoryCreateDto, Category>();
            CreateMap<CategoryUpdateDto, Category>();
            CreateMap<Category, CategoryListDto>()
                .ConstructUsing(src => new CategoryListDto(
                    src.Id,
                    src.Name,
                    src.Description,
                    src.BookCategories.Count,
                    src.CreatedAt
                ));
            CreateMap<Category, CategoryDetailDto>()
                .ConstructUsing(src => new CategoryDetailDto(
                    src.Id,
                    src.Name,
                    src.Description,
                    src.BookCategories.Count,
                    src.CreatedAt,
                    src.UpdatedAt
                ));

            // Book
            CreateMap<BookCreateDto, Book>()
                .ForMember(d => d.AvailableCopies, opt => opt.MapFrom(s => s.TotalCopies))
                .ForMember(d => d.BookCategories, opt => opt.Ignore())
                .ForMember(d => d.Author, opt => opt.Ignore())
                .ForMember(d => d.Loans, opt => opt.Ignore());

            CreateMap<BookUpdateDto, Book>()
                .ForMember(d => d.BookCategories, opt => opt.Ignore())
                .ForMember(d => d.Author, opt => opt.Ignore())
                .ForMember(d => d.Loans, opt => opt.Ignore())
                .ForMember(d => d.AvailableCopies, opt => opt.Ignore());

            CreateMap<Book, BookListDto>()
                .ConstructUsing(src => new BookListDto(
                    src.Id,
                    src.Title,
                    src.ISBN,
                    src.PublishedYear,
                    src.AuthorId,
                    src.Author != null ? $"{src.Author.FirstName} {src.Author.LastName}".Trim() : string.Empty,
                    src.BookCategories.Select(bc => bc.Category.Name).ToList(),
                    src.TotalCopies,
                    src.AvailableCopies
                ));

            CreateMap<Book, BookDetailDto>()
                .ConstructUsing(src => new BookDetailDto(
                    src.Id,
                    src.Title,
                    src.ISBN,
                    src.PublishedYear,
                    src.TotalCopies,
                    src.AvailableCopies,
                    src.AuthorId,
                    src.Author != null ? $"{src.Author.FirstName} {src.Author.LastName}".Trim() : string.Empty,
                    src.BookCategories.Select(bc => bc.CategoryId).ToList(),
                    src.BookCategories.Select(bc => bc.Category.Name).ToList(),
                    src.Loans.Count(l => l.Status != LoanStatus.Returned),
                    src.CreatedAt,
                    src.UpdatedAt
                ));

            // Member
            CreateMap<MemberCreateDto, Member>();
            CreateMap<MemberUpdateDto, Member>();
            CreateMap<Member, MemberListDto>()
                .ConstructUsing(src => new MemberListDto(
                    src.Id,
                    src.FullName,
                    src.Email,
                    src.Phone,
                    src.IsActive,
                    src.Loans.Count(l => l.Status != LoanStatus.Returned),
                    src.CreatedAt
                ));
            CreateMap<Member, MemberDetailDto>()
                .ConstructUsing(src => new MemberDetailDto(
                    src.Id,
                    src.FullName,
                    src.Email,
                    src.Phone,
                    src.IsActive,
                    src.Loans.Count,
                    src.Loans.Count(l => l.Status != LoanStatus.Returned),
                    src.Loans.Sum(l => l.LateFee),
                    src.CreatedAt,
                    src.UpdatedAt
                ));

            // Loan
            CreateMap<LoanCreateDto, Loan>()
                .ForMember(d => d.LoanDate, opt => opt.MapFrom(_ => DateTime.UtcNow))
                .ForMember(d => d.DueDate, opt => opt.MapFrom(s => DateTime.UtcNow.AddDays(s.LoanDays)))
                .ForMember(d => d.Status, opt => opt.MapFrom(_ => LoanStatus.Active));

            CreateMap<Loan, LoanListDto>()
                .ConstructUsing(src => new LoanListDto(
                    src.Id,
                    src.BookId,
                    src.Book != null ? src.Book.Title : string.Empty,
                    src.MemberId,
                    src.Member != null ? src.Member.FullName : string.Empty,
                    src.LoanDate,
                    src.DueDate,
                    src.ReturnDate,
                    src.LateFee,
                    src.Status
                ));

            CreateMap<Loan, LoanDetailDto>()
                .ConstructUsing(src => new LoanDetailDto(
                    src.Id,
                    src.BookId,
                    src.Book != null ? src.Book.Title : string.Empty,
                    src.Book != null ? src.Book.ISBN : string.Empty,
                    src.MemberId,
                    src.Member != null ? src.Member.FullName : string.Empty,
                    src.Member != null ? src.Member.Email : string.Empty,
                    src.LoanDate,
                    src.DueDate,
                    src.ReturnDate,
                    src.LateFee,
                    src.Status,
                    src.CreatedAt,
                    src.UpdatedAt
                ));
        }
                
    }
}
