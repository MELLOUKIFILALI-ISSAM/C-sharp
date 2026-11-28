using BookStore.Domain.Entities;

namespace BookStore.Domain.Repositories;

public interface IBookRepository
{
    Task<List<Book>> SearchAsync(int? authorId, int? subjectId, decimal? minPrice, decimal? maxPrice, bool? inStock);
    Task<Book?> GetByIdAsync(int id);
    Task<List<Book>> GetByIdsAsync(List<int> ids);
    Task<List<Book>> GetByAuthorIdAsync(int authorId);
    Task<List<Book>> GetBySubjectIdAsync(int subjectId);
    Task<List<Book>> GetPurchasedByClientAsync(int clientId);
    Task<bool> IsbnExistsAsync(string isbn, int? excludedBookId);
    Task<bool> IsReferencedAsync(int bookId);
    Task<int> AddAsync(Book book);
    Task UpdateAsync(Book book);
    Task DeleteAsync(Book book);
}