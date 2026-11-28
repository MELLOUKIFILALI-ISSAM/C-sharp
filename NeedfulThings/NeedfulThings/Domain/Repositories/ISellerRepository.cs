using BookStore.Domain.Entities;

namespace BookStore.Domain.Repositories;

public interface ISellerRepository
{
    Task<List<Seller>> GetAllAsync();
    Task<Seller?> GetByIdAsync(int id);
    Task<bool> VatExistsAsync(string vat);
    Task<int> AddAsync(Seller seller);
    Task<List<SellerItem>> GetItemsBySellerAsync(int sellerId);
    Task<List<SellerItem>> GetItemsByBookAsync(int bookId);
    Task<SellerItem?> GetItemAsync(int sellerId, int bookId);
    Task AddItemAsync(SellerItem item);
    Task SaveChangesAsync();
    Task DeleteItemAsync(SellerItem item);
}