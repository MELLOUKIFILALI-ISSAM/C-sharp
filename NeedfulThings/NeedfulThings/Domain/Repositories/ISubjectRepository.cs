using BookStore.Domain.Entities;

namespace BookStore.Domain.Repositories;

public interface ISubjectRepository
{
    Task<List<Subject>> GetAllAsync();
    Task<Subject?> GetByIdAsync(int id);
}