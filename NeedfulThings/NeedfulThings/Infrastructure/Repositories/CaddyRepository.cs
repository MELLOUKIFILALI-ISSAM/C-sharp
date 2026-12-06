using BookStore.Domain.Entities;
using BookStore.Domain.Enum;
using BookStore.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Infrastructure.Repositories;

public class CaddyRepository : ICaddyRepository
{
    private readonly BookStoreContext context;

    public CaddyRepository(BookStoreContext context)
    {
        this.context = context;
    }

    public async Task<List<Caddy>> SearchAsync(int? clientId, DateTime? from, DateTime? toExclusive, bool? payed)
    {
        IQueryable<Caddy> query = context.Caddies
            .Include(c => c.Items)
            .ThenInclude(i => i.Book);

        if (clientId.HasValue)
        {
            query = query.Where(c => c.ClientId == clientId.Value);
        }

        if (from.HasValue)
        {
            query = query.Where(c => c.Date >= from.Value);
        }

        if (toExclusive.HasValue)
        {
            query = query.Where(c => c.Date < toExclusive.Value);
        }

        if (payed.HasValue)
        {
            query = query.Where(c => c.Payed == payed.Value);
        }

        return await query.OrderBy(c => c.Date).ToListAsync();
    }

    public async Task<List<Caddy>> GetByBookIdAsync(int bookId)
    {
        return await context.Caddies
            .Include(c => c.Items)
            .ThenInclude(i => i.Book)
            .Where(c => c.Items.Any(i => i.BookId == bookId))
            .OrderBy(c => c.Date)
            .ToListAsync();
    }

    public async Task<Caddy?> GetByIdAsync(int id)
    {
        return await context.Caddies
            .Include(c => c.Items)
            .ThenInclude(i => i.Book)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<int> AddAsync(Caddy caddy)
    {
        await context.Caddies.AddAsync(caddy);
        await context.SaveChangesAsync();
        return caddy.Id;
    }

    public async Task SaveChangesAsync()
    {
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Caddy caddy)
    {
        context.Caddies.Remove(caddy);
        await context.SaveChangesAsync();
    }

    public async Task<PaymentResult> PayAsync(int caddyId, decimal amount, List<CaddyLine> lines)
    {
        await using var transaction = await context.Database.BeginTransactionAsync();

        int updatedCaddies = await context.Caddies
            .Where(c => c.Id == caddyId && c.Payed == false)
            .ExecuteUpdateAsync(s => s
                .SetProperty(c => c.Payed, true)
                .SetProperty(c => c.Amount, amount));

        if (updatedCaddies == 0)
        {
            await transaction.RollbackAsync();
            return PaymentResult.AlreadyPaid;
        }

        foreach (CaddyLine line in lines)
        {
            int bookId = line.BookId;
            int quantity = line.Quantity;

            int updatedBooks = await context.Books
                .Where(b => b.Id == bookId && b.StockQuantity >= quantity)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(b => b.StockQuantity, b => b.StockQuantity - quantity));

            if (updatedBooks == 0)
            {
                await transaction.RollbackAsync();
                return PaymentResult.InsufficientStock;
            }
        }

        await transaction.CommitAsync();
        return PaymentResult.Paid;
    }
}