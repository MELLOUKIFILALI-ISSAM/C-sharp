using BookStore.Domain.Entities;

namespace BookStore.Domain.Repositories;

public interface IClientRepository
{
    Task<List<Client>> GetAllAsync();
    Task<Client?> GetByIdAsync(int id);
    Task<bool> EmailExistsAsync(string email, int? excludedClientId);
    Task<bool> HasCaddiesAsync(int clientId);
    Task<int> AddAsync(Client client);
    Task SaveChangesAsync();
    Task DeleteAsync(Client client);
}