using BookStore.Domain.Entities;
using BookStore.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Infrastructure.Repositories;

public class BookRepository : IBookRepository
{
    private readonly BookStoreContext context;

    public BookRepository(BookStoreContext context)
    {
        this.context = context;
    }

    public async Task<List<Book>> SearchAsync(int? authorId, int? subjectId, decimal? minPrice, decimal? maxPrice, bool? inStock)
    {
        IQueryable<Book> query = context.Books
            // .AsQueryable()
            .Include(b => b.Author)
            .Include(b => b.Subject);

        if (authorId.HasValue)
        {
            query = query.Where(b => b.AuthorId == authorId.Value);
        }

        if (subjectId.HasValue)
        {
            query = query.Where(b => b.SubjectId == subjectId.Value);
        }

        if (minPrice.HasValue)
        {
            query = query.Where(b => b.Price >= minPrice.Value);
        }

        if (maxPrice.HasValue)
        {
            query = query.Where(b => b.Price <= maxPrice.Value);
        }

        if (inStock.HasValue)
        {
            if (inStock.Value)
            {
                query = query.Where(b => b.StockQuantity > 0);
            }
            else
            {
                query = query.Where(b => b.StockQuantity == 0);
            }
        }

        return await query.OrderBy(b => b.Id).ToListAsync();
    }

    public async Task<Book?> GetByIdAsync(int id)
    {
        return await context.Books
            .Include(b => b.Author)
            .Include(b => b.Subject)
            .FirstOrDefaultAsync(b => b.Id == id);
    }

    public async Task<List<Book>> GetByIdsAsync(List<int> ids)
    {
        return await context.Books
            .Where(b => ids.Contains(b.Id))
            .ToListAsync();
    }

    public async Task<List<Book>> GetByAuthorIdAsync(int authorId)
    {
        return await context.Books
            .Include(b => b.Author)
            .Include(b => b.Subject)
            .Where(b => b.AuthorId == authorId)
            .OrderBy(b => b.Id)
            .ToListAsync();
    }

    public async Task<List<Book>> GetBySubjectIdAsync(int subjectId)
    {
        return await context.Books
            .Include(b => b.Author)
            .Include(b => b.Subject)
            .Where(b => b.SubjectId == subjectId)
            .OrderBy(b => b.Id)
            .ToListAsync();
    }

    public async Task<List<Book>> GetPurchasedByClientAsync(int clientId)
    {
        return await context.Books
            .Include(b => b.Author)
            .Include(b => b.Subject)
            .Where(b => b.CaddyItems.Any(i => i.Caddy!.Payed && i.Caddy.ClientId == clientId))
            .OrderBy(b => b.Id)
            .ToListAsync();
    }

    public async Task<bool> IsbnExistsAsync(string isbn, int? excludedBookId)
    {
        IQueryable<Book> query = context.Books.Where(b => b.Isbn == isbn);

        if (excludedBookId.HasValue)
        {
            query = query.Where(b => b.Id != excludedBookId.Value);
        }

        return await query.AnyAsync();
    }

    public async Task<bool> IsReferencedAsync(int bookId)
    {
        bool inCaddy = await context.CaddyItems.AnyAsync(i => i.BookId == bookId);
        if (inCaddy)
        {
            return true;
        }

        bool inSeller = await context.SellerItems.AnyAsync(si => si.BookId == bookId);
        return inSeller;
    }

    public async Task<int> AddAsync(Book book)
    {
        await context.Books.AddAsync(book);
        await context.SaveChangesAsync();
        return book.Id;
    }

    public async Task UpdateAsync(Book book)
    {
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Book book)
    {
        context.Books.Remove(book);
        await context.SaveChangesAsync();
    }
}