using BookStore.Domain.Entities;
using BookStore.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Infrastructure.Repositories;

public class ClientRepository : IClientRepository
{
    private readonly BookStoreContext context;

    public ClientRepository(BookStoreContext context)
    {
        this.context = context;
    }

    public async Task<List<Client>> GetAllAsync()
    {
        return await context.Clients.OrderBy(c => c.Id).ToListAsync();
    }

    public async Task<Client?> GetByIdAsync(int id)
    {
        return await context.Clients.FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<bool> EmailExistsAsync(string email, int? excludedClientId)
    {
        IQueryable<Client> query = context.Clients.Where(c => c.Email == email);

        if (excludedClientId.HasValue)
        {
            query = query.Where(c => c.Id != excludedClientId.Value);
        }

        return await query.AnyAsync();
    }

    public async Task<bool> HasCaddiesAsync(int clientId)
    {
        return await context.Caddies.AnyAsync(c => c.ClientId == clientId);
    }

    public async Task<int> AddAsync(Client client)
    {
        await context.Clients.AddAsync(client);
        await context.SaveChangesAsync();
        return client.Id;
    }

    public async Task SaveChangesAsync()
    {
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Client client)
    {
        context.Clients.Remove(client);
        await context.SaveChangesAsync();
    }
}