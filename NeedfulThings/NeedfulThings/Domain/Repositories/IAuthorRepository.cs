using BookStore.Domain.Entities;

namespace BookStore.Domain.Repositories;

public interface IAuthorRepository
{
    Task<List<Author>> GetAllAsync();
    Task<Author?> GetByIdAsync(int id);
    Task<int> AddAsync(Author author);
    Task SaveChangesAsync();
}