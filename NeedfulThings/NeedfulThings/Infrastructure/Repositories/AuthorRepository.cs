using BookStore.Domain.Entities;
using BookStore.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Infrastructure.Repositories;

public class AuthorRepository : IAuthorRepository
{
    private readonly BookStoreContext context;

    public AuthorRepository(BookStoreContext context)
    {
        this.context = context;
    }

    public async Task<List<Author>> GetAllAsync()
    {
        return await context.Authors.OrderBy(a => a.Id).ToListAsync();
    }

    public async Task<Author?> GetByIdAsync(int id)
    {
        return await context.Authors.FirstOrDefaultAsync(a => a.Id == id);
    }

    public async Task<int> AddAsync(Author author)
    {
        await context.Authors.AddAsync(author);
        await context.SaveChangesAsync();
        return author.Id;
    }

    public async Task SaveChangesAsync()
    {
        await context.SaveChangesAsync();
    }
}