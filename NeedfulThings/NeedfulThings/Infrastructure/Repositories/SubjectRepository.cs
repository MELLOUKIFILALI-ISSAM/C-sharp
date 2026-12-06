using BookStore.Domain.Entities;
using BookStore.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Infrastructure.Repositories;

public class SubjectRepository : ISubjectRepository
{
    private readonly BookStoreContext context;

    public SubjectRepository(BookStoreContext context)
    {
        this.context = context;
    }

    public async Task<List<Subject>> GetAllAsync()
    {
        return await context.Subjects.OrderBy(s => s.Id).ToListAsync();
    }

    public async Task<Subject?> GetByIdAsync(int id)
    {
        return await context.Subjects.FirstOrDefaultAsync(s => s.Id == id);
    }
}