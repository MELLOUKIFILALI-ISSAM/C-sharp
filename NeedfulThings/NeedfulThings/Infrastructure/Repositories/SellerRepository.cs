using BookStore.Domain.Entities;
using BookStore.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Infrastructure.Repositories;

public class SellerRepository : ISellerRepository
{
    private readonly BookStoreContext context;

    public SellerRepository(BookStoreContext context)
    {
        this.context = context;
    }

    public async Task<List<Seller>> GetAllAsync()
    {
        return await context.Sellers.OrderBy(s => s.Id).ToListAsync();
    }

    public async Task<Seller?> GetByIdAsync(int id)
    {
        return await context.Sellers.FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task<bool> VatExistsAsync(string vat)
    {
        return await context.Sellers.AnyAsync(s => s.Vat == vat);
    }

    public async Task<int> AddAsync(Seller seller)
    {
        await context.Sellers.AddAsync(seller);
        await context.SaveChangesAsync();
        return seller.Id;
    }

    public async Task<List<SellerItem>> GetItemsBySellerAsync(int sellerId)
    {
        return await context.SellerItems
            .Include(si => si.Book)
            .Where(si => si.SellerId == sellerId)
            .OrderBy(si => si.BookId)
            .ToListAsync();
    }

    public async Task<List<SellerItem>> GetItemsByBookAsync(int bookId)
    {
        return await context.SellerItems
            .Include(si => si.Seller)
            .Where(si => si.BookId == bookId)
            .OrderBy(si => si.SellerId)
            .ToListAsync();
    }

    public async Task<SellerItem?> GetItemAsync(int sellerId, int bookId)
    {
        return await context.SellerItems
            .Include(si => si.Book)
            .FirstOrDefaultAsync(si => si.SellerId == sellerId && si.BookId == bookId);
    }

    public async Task AddItemAsync(SellerItem item)
    {
        await context.SellerItems.AddAsync(item);
        await context.SaveChangesAsync();
    }

    public async Task SaveChangesAsync()
    {
        await context.SaveChangesAsync();
    }

    public async Task DeleteItemAsync(SellerItem item)
    {
        context.SellerItems.Remove(item);
        await context.SaveChangesAsync();
    }
}