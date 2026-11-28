using BookStore.Domain.Entities;
using BookStore.Domain.Enum;

namespace BookStore.Domain.Repositories;

public interface ICaddyRepository
{
    Task<List<Caddy>> SearchAsync(int? clientId, DateTime? from, DateTime? toExclusive, bool? payed);
    Task<List<Caddy>> GetByBookIdAsync(int bookId);
    Task<Caddy?> GetByIdAsync(int id);
    Task<int> AddAsync(Caddy caddy);
    Task SaveChangesAsync();
    Task DeleteAsync(Caddy caddy);
    Task<PaymentResult> PayAsync(int caddyId, decimal amount, List<CaddyLine> lines);
}