using BookStore.Application.DTOs;
using BookStore.Application.Mappers;
using BookStore.Application.Validators;
using BookStore.Domain.Entities;
using BookStore.Domain.Exceptions;
using BookStore.Domain.Repositories;

namespace BookStore.Application.Services;

public class AuthorService
{
    private readonly IAuthorRepository authors;
    private readonly IBookRepository books;
    private readonly AuthorMapper authorMapper;
    private readonly BookMapper bookMapper;

    public AuthorService(IAuthorRepository authors, IBookRepository books, AuthorMapper authorMapper, BookMapper bookMapper)
    {
        this.authors = authors;
        this.books = books;
        this.authorMapper = authorMapper;
        this.bookMapper = bookMapper;
    }

    public async Task<List<AuthorDto>> GetAll()
    {
        List<Author> list = await authors.GetAllAsync();
        List<AuthorDto> result = new List<AuthorDto>();

        foreach (Author author in list)
        {
            result.Add(authorMapper.ToDto(author));
        }

        return result;
    }

    public async Task<AuthorDto> GetById(int id)
    {
        Author author = await GetAuthorOrThrow(id);
        return authorMapper.ToDto(author);
    }

    public async Task<AuthorDto> Create(AuthorInputDto dto)
    {
        Check(dto);

        Author author = authorMapper.ToEntity(dto);
        Clean(author);

        await authors.AddAsync(author);
        return authorMapper.ToDto(author);
    }

    public async Task Update(int id, AuthorInputDto dto)
    {
        Author author = await GetAuthorOrThrow(id);
        Check(dto);

        authorMapper.ToEntity(dto, author);
        Clean(author);

        await authors.SaveChangesAsync();
    }

    public async Task<List<BookDto>> GetBooks(int id)
    {
        await GetAuthorOrThrow(id);

        List<Book> list = await books.GetByAuthorIdAsync(id);
        List<BookDto> result = new List<BookDto>();

        foreach (Book book in list)
        {
            result.Add(bookMapper.ToDto(book));
        }

        return result;
    }

    private async Task<Author> GetAuthorOrThrow(int id)
    {
        Author? author = await authors.GetByIdAsync(id);

        if (author == null)
        {
            throw new NotFoundException("Author " + id + " not found.");
        }

        return author;
    }

    private static void Check(AuthorInputDto dto)
    {
        StringRules.Required(dto.LastName, "LastName");
        StringRules.Required(dto.FirstName, "FirstName");

        DateOnly today = DateOnly.FromDateTime(DateTime.Today);

        if (dto.BirthDate >= today)
        {
            throw new ValidationException("BirthDate must be before today.");
        }
    }

    private static void Clean(Author author)
    {
        author.LastName = author.LastName.Trim();
        author.FirstName = author.FirstName.Trim();
    }
}