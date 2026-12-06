using BookStore.Application.DTOs;
using BookStore.Application.Mappers;
using BookStore.Domain.Entities;
using BookStore.Domain.Exceptions;
using BookStore.Domain.Repositories;

namespace BookStore.Application.Services;

public class SubjectService
{
    private readonly ISubjectRepository subjects;
    private readonly IBookRepository books;
    private readonly SubjectMapper subjectMapper;
    private readonly BookMapper bookMapper;

    public SubjectService(ISubjectRepository subjects, IBookRepository books, SubjectMapper subjectMapper, BookMapper bookMapper)
    {
        this.subjects = subjects;
        this.books = books;
        this.subjectMapper = subjectMapper;
        this.bookMapper = bookMapper;
    }

    public async Task<List<SubjectDto>> GetAll()
    {
        List<Subject> list = await subjects.GetAllAsync();
        List<SubjectDto> result = new List<SubjectDto>();

        foreach (Subject subject in list)
        {
            result.Add(subjectMapper.ToDto(subject));
        }

        return result;
    }

    public async Task<SubjectDto> GetById(int id)
    {
        Subject? subject = await subjects.GetByIdAsync(id);

        if (subject == null)
        {
            throw new NotFoundException("Subject " + id + " not found.");
        }

        return subjectMapper.ToDto(subject);
    }

    public async Task<List<BookDto>> GetBooks(int id)
    {
        Subject? subject = await subjects.GetByIdAsync(id);

        if (subject == null)
        {
            throw new NotFoundException("Subject " + id + " not found.");
        }

        List<Book> list = await books.GetBySubjectIdAsync(id);
        List<BookDto> result = new List<BookDto>();

        foreach (Book book in list)
        {
            result.Add(bookMapper.ToDto(book));
        }

        return result;
    }
}