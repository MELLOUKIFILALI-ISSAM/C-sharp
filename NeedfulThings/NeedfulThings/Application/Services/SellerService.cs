using BookStore.Application.DTOs;
using BookStore.Application.Mappers;
using BookStore.Application.Validators;
using BookStore.Domain.Entities;
using BookStore.Domain.Exceptions;
using BookStore.Domain.Repositories;

namespace BookStore.Application.Services;

public class SellerService
{
    private readonly ISellerRepository sellers;
    private readonly IBookRepository books;
    private readonly SellerMapper mapper;

    public SellerService(ISellerRepository sellers, IBookRepository books, SellerMapper mapper)
    {
        this.sellers = sellers;
        this.books = books;
        this.mapper = mapper;
    }

    public async Task<List<SellerDto>> GetAll()
    {
        List<Seller> list = await sellers.GetAllAsync();
        List<SellerDto> result = new List<SellerDto>();

        foreach (Seller seller in list)
        {
            result.Add(mapper.ToDto(seller));
        }

        return result;
    }

    public async Task<SellerDto> GetById(int id)
    {
        Seller seller = await GetSellerOrThrow(id);
        return mapper.ToDto(seller);
    }

    public async Task<SellerDto> Create(SellerInputDto dto)
    {
        string name = StringRules.Required(dto.Name, "Name");
        string vat = StringRules.Required(dto.Vat, "Vat");

        bool vatExists = await sellers.VatExistsAsync(vat);
        if (vatExists)
        {
            throw new ConflictException("Vat " + vat + " is already used.");
        }

        Seller seller = mapper.ToEntity(dto);
        seller.Name = name;
        seller.Vat = vat;

        await sellers.AddAsync(seller);
        return mapper.ToDto(seller);    
    }

    public async Task<List<SellerBookDto>> GetBooks(int sellerId)
    {
        await GetSellerOrThrow(sellerId);

        List<SellerItem> items = await sellers.GetItemsBySellerAsync(sellerId);
        List<SellerBookDto> result = new List<SellerBookDto>();

        foreach (SellerItem item in items)
        {
            result.Add(mapper.ToDto(item));
        }

        return result;
    }

    public async Task<List<BookSellerDto>> GetSellersOfBook(int bookId)
    {
        Book? book = await books.GetByIdAsync(bookId);

        if (book == null)
        {
            throw new NotFoundException("Book " + bookId + " not found.");
        }

        List<SellerItem> items = await sellers.GetItemsByBookAsync(bookId);
        List<BookSellerDto> result = new List<BookSellerDto>();

        foreach (SellerItem item in items)
        {
            result.Add(mapper.ToBookSellerDto(item));
        }

        return result;
    }

    public async Task<SellerBookDto> AddBook(int sellerId, SellerBookCreateDto dto)
    {
        await GetSellerOrThrow(sellerId);

        Book? book = await books.GetByIdAsync(dto.BookId);
        if (book == null)
        {
            throw new ValidationException("Book " + dto.BookId + " does not exist.");
        }

        decimal price = book.Price;
        if (dto.Price.HasValue)
        {
            price = dto.Price.Value;
        }

        CheckPrice(price);

        SellerItem? existing = await sellers.GetItemAsync(sellerId, dto.BookId);
        if (existing != null)
        {
            throw new ConflictException("The seller already offers book " + dto.BookId + ".");
        }

        SellerItem item = new SellerItem();
        item.SellerId = sellerId;
        item.BookId = dto.BookId;
        item.Book = book;
        item.QuantityInStock = dto.QuantityInStock;
        item.Price = price;

        await sellers.AddItemAsync(item);
        return mapper.ToDto(item);
    }

    public async Task UpdateBook(int sellerId, int bookId, SellerBookUpdateDto dto)
    {
        await GetSellerOrThrow(sellerId);

        SellerItem? item = await sellers.GetItemAsync(sellerId, bookId);
        if (item == null)
        {
            throw new NotFoundException("Seller " + sellerId + " does not offer book " + bookId + ".");
        }

        if (dto.Price.HasValue)
        {
            CheckPrice(dto.Price.Value);
            item.Price = dto.Price.Value;
        }

        item.QuantityInStock = dto.QuantityInStock;
        await sellers.SaveChangesAsync();
    }

    public async Task RemoveBook(int sellerId, int bookId)
    {
        await GetSellerOrThrow(sellerId);

        SellerItem? item = await sellers.GetItemAsync(sellerId, bookId);
        if (item == null)
        {
            throw new NotFoundException("Seller " + sellerId + " does not offer book " + bookId + ".");
        }

        await sellers.DeleteItemAsync(item);
    }

    private async Task<Seller> GetSellerOrThrow(int id)
    {
        Seller? seller = await sellers.GetByIdAsync(id);

        if (seller == null)
        {
            throw new NotFoundException("Seller " + id + " not found.");
        }

        return seller;
    }

    private static void CheckPrice(decimal price)
    {
        if (price <= 0 || price > 99999999.99m)
        {
            throw new ValidationException("Price must be greater than 0.");
        }

        if (Math.Round(price, 2) != price)
        {
            throw new ValidationException("Price must have at most 2 decimals.");
        }
    }
}