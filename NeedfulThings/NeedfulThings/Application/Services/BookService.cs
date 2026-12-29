using BookStore.Application.DTOs;
using BookStore.Application.Mappers;
using BookStore.Application.Validators;
using BookStore.Domain.Entities;
using BookStore.Domain.Exceptions;
using BookStore.Domain.Repositories;

namespace BookStore.Application.Services;

public class BookService
{
    private readonly IBookRepository books;
    private readonly IAuthorRepository authors;
    private readonly ISubjectRepository subjects;
    private readonly BookMapper bookMapper;
    private readonly AuthorMapper authorMapper;
    private readonly SubjectMapper subjectMapper;

    public BookService(
        IBookRepository books,
        IAuthorRepository authors,
        ISubjectRepository subjects,
        BookMapper bookMapper,
        AuthorMapper authorMapper,
        SubjectMapper subjectMapper)
    {
        this.books = books;
        this.authors = authors;
        this.subjects = subjects;
        this.bookMapper = bookMapper;
        this.authorMapper = authorMapper;
        this.subjectMapper = subjectMapper;
    }

    public async Task<List<BookDto>> GetAll(int? authorId, int? subjectId, decimal? minPrice, decimal? maxPrice, bool? inStock)
    {
        if (minPrice.HasValue && maxPrice.HasValue)
        {
            if (minPrice.Value > maxPrice.Value)
            {
                throw new ValidationException("minPrice must be lower than or equal to maxPrice.");
            }
        }

        List<Book> list = await books.SearchAsync(authorId, subjectId, minPrice, maxPrice, inStock);
        List<BookDto> result = new List<BookDto>();

        foreach (Book book in list)
        {
            result.Add(bookMapper.ToDto(book));
        }

        return result;
    }

    public async Task<BookDto> GetById(int id)
    {
        Book book = await GetBookOrThrow(id);
        return bookMapper.ToDto(book);
    }

    public async Task<BookDto> Create(BookInputDto dto)
    {
        Book book = new Book();
        await Fill(book, dto, null);
        await books.AddAsync(book);
        return bookMapper.ToDto(book);
    }

    public async Task Update(int id, BookInputDto dto)
    {
        Book book = await GetBookOrThrow(id);
        await Fill(book, dto, id);
        await books.UpdateAsync(book);
    }

    public async Task Delete(int id)
    {
        Book book = await GetBookOrThrow(id);

        bool referenced = await books.IsReferencedAsync(id);
        if (referenced)
        {
            throw new ConflictException("The book is still referenced by a caddy or a seller.");
        }

        await books.DeleteAsync(book);
    }

    public async Task<SubjectDto> GetSubject(int bookId)
    {
        Book book = await GetBookOrThrow(bookId);
        Subject? subject = await subjects.GetByIdAsync(book.SubjectId);

        if (subject == null)
        {
            throw new NotFoundException("Subject " + book.SubjectId + " not found.");
        }

        return subjectMapper.ToDto(subject);
    }

    public async Task ChangeSubject(int bookId, int subjectId)
    {
        Book book = await GetBookOrThrow(bookId);
        Subject? subject = await subjects.GetByIdAsync(subjectId);

        if (subject == null)
        {
            throw new NotFoundException("Subject " + subjectId + " not found.");
        }

        book.SubjectId = subjectId;
        await books.UpdateAsync(book);
    }

    public async Task<AuthorDto> GetAuthor(int bookId)
    {
        Book book = await GetBookOrThrow(bookId);
        Author? author = await authors.GetByIdAsync(book.AuthorId);

        if (author == null)
        {
            throw new NotFoundException("Author " + book.AuthorId + " not found.");
        }

        return authorMapper.ToDto(author);
    }

    public async Task ChangeAuthor(int bookId, int authorId)
    {
        Book book = await GetBookOrThrow(bookId);
        Author? author = await authors.GetByIdAsync(authorId);

        if (author == null)
        {
            throw new NotFoundException("Author " + authorId + " not found.");
        }

        book.AuthorId = authorId;
        await books.UpdateAsync(book);
    }

    private async Task<Book> GetBookOrThrow(int id)
    {
        Book? book = await books.GetByIdAsync(id);

        if (book == null)
        {
            throw new NotFoundException("Book " + id + " not found.");
        }

        return book;
    }

    private async Task Fill(Book book, BookInputDto dto, int? excludedBookId)
    {
        string title = StringRules.Required(dto.Title, "Title");
        string isbn = StringRules.Required(dto.Isbn, "Isbn");

        if (IsbnValidator.IsValid(isbn) == false)
        {
            throw new ValidationException("Isbn must be a valid ISBN-13 with 13 digits and no separators.");
        }

        if (dto.Price <= 0 || dto.Price > 99999999.99m)
        {
            throw new ValidationException("Price must be greater than 0.");
        }

        if (Math.Round(dto.Price, 2) != dto.Price)
        {
            throw new ValidationException("Price must have at most 2 decimals.");
        }

        int currentYear = DateTime.Now.Year;
        if (dto.PublishYear < 1450 || dto.PublishYear > currentYear)
        {
            throw new ValidationException("PublishYear must be between 1450 and " + currentYear + ".");
        }

        Author? author = await authors.GetByIdAsync(dto.AuthorId);
        if (author == null)
        {
            throw new ValidationException("Author " + dto.AuthorId + " does not exist.");
        }

        Subject? subject = await subjects.GetByIdAsync(dto.SubjectId);
        if (subject == null)
        {
            throw new ValidationException("Subject " + dto.SubjectId + " does not exist.");
        }

        bool isbnExists = await books.IsbnExistsAsync(isbn, excludedBookId);
        if (isbnExists)
        {
            throw new ConflictException("Isbn " + isbn + " is already used.");
        }

        book.Title = title;
        book.Isbn = isbn;
        book.AuthorId = dto.AuthorId;
        book.SubjectId = dto.SubjectId;
        book.PageCount = dto.PageCount;
        book.StockQuantity = dto.StockQuantity;
        book.Price = dto.Price;
        book.PublishYear = dto.PublishYear;
    }
}