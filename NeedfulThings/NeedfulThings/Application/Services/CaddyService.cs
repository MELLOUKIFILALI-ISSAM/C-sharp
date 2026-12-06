using BookStore.Application.DTOs;
using BookStore.Application.Mappers;
using BookStore.Domain.Entities;
using BookStore.Domain.Enum;
using BookStore.Domain.Exceptions;
using BookStore.Domain.Repositories;

namespace BookStore.Application.Services;

public class CaddyService
{
    private readonly ICaddyRepository caddies;
    private readonly IBookRepository books;
    private readonly IClientRepository clients;
    private readonly CaddyMapper mapper;
    private readonly ClientMapper clientMapper;

    public CaddyService(
        ICaddyRepository caddies,
        IBookRepository books,
        IClientRepository clients,
        CaddyMapper mapper,
        ClientMapper clientMapper)
    {
        this.caddies = caddies;
        this.books = books;
        this.clients = clients;
        this.mapper = mapper;
        this.clientMapper = clientMapper;
    }

    public async Task<List<CaddyDto>> GetAll(int? clientId, DateOnly? fromDate, DateOnly? toDate, bool? payed)
    {
        if (fromDate.HasValue && toDate.HasValue)
        {
            if (fromDate.Value > toDate.Value)
            {
                throw new ValidationException("from must be before or equal to to.");
            }
        }

        DateTime? from = null;
        if (fromDate.HasValue)
        {
            from = fromDate.Value.ToDateTime(TimeOnly.MinValue);
        }

        DateTime? toExclusive = null;
        if (toDate.HasValue)
        {
            toExclusive = toDate.Value.AddDays(1).ToDateTime(TimeOnly.MinValue);
        }

        List<Caddy> list = await caddies.SearchAsync(clientId, from, toExclusive, payed);
        return await RefreshAndMap(list);
    }

    public async Task<List<CaddyDto>> GetByClient(int clientId, DateOnly? fromDate, DateOnly? toDate, bool? payed)
    {
        await GetClientOrThrow(clientId);
        return await GetAll(clientId, fromDate, toDate, payed);
    }

    public async Task<List<CaddyDto>> GetByBook(int bookId)
    {
        Book? book = await books.GetByIdAsync(bookId);

        if (book == null)
        {
            throw new NotFoundException("Book " + bookId + " not found.");
        }

        List<Caddy> list = await caddies.GetByBookIdAsync(bookId);
        return await RefreshAndMap(list);
    }

    public async Task<CaddyDto> GetById(int id)
    {
        Caddy caddy = await GetCaddyOrThrow(id);
        await Refresh(caddy);
        return mapper.ToDto(caddy);
    }

    public async Task<CaddyDto> CreateFromBody(CaddyCreateDto dto)
    {
        Client? client = await clients.GetByIdAsync(dto.ClientId);

        if (client == null)
        {
            throw new ValidationException("Client " + dto.ClientId + " does not exist.");
        }

        return await Insert(dto.ClientId);
    }

    public async Task<CaddyDto> CreateForClient(int clientId)
    {
        await GetClientOrThrow(clientId);
        return await Insert(clientId);
    }

    public async Task<ClientDto> GetClient(int caddyId)
    {
        Caddy caddy = await GetCaddyOrThrow(caddyId);
        Client client = await GetClientOrThrow(caddy.ClientId);
        return clientMapper.ToDto(client);
    }

    public async Task Update(int id, CaddyUpdateDto dto)
    {
        Caddy caddy = await GetCaddyOrThrow(id);
        EnsureNotPayed(caddy);
        RecalculateAmount(caddy);

        if (dto.Payed == false)
        {
            await caddies.SaveChangesAsync();
            return;
        }

        if (caddy.Items.Count == 0)
        {
            throw new ConflictException("An empty caddy cannot be paid.");
        }

        List<CaddyLine> lines = new List<CaddyLine>();

        foreach (CaddyItem item in caddy.Items)
        {
            if (item.Book == null)
            {
                throw new ConflictException("Book " + item.BookId + " is missing.");
            }

            if (item.Quantity > item.Book.StockQuantity)
            {
                throw new ConflictException("Insufficient stock for book " + item.BookId + ".");
            }

            lines.Add(new CaddyLine(item.BookId, item.Quantity));
        }

        lines.Sort(CompareLines);

        PaymentResult result = await caddies.PayAsync(caddy.Id, caddy.Amount, lines);

        if (result == PaymentResult.AlreadyPaid)
        {
            throw new ConflictException("The caddy is already paid.");
        }

        if (result == PaymentResult.InsufficientStock)
        {
            throw new ConflictException("Insufficient stock for at least one book.");
        }
    }

    public async Task Delete(int id)
    {
        Caddy caddy = await GetCaddyOrThrow(id);
        EnsureNotPayed(caddy);
        await caddies.DeleteAsync(caddy);
    }

    public async Task<List<CaddyItemDto>> GetItems(int caddyId)
    {
        Caddy caddy = await GetCaddyOrThrow(caddyId);
        await Refresh(caddy);

        List<CaddyItemDto> result = new List<CaddyItemDto>();

        foreach (CaddyItem item in caddy.Items)
        {
            result.Add(mapper.ToDto(item));
        }

        return result;
    }

    public async Task<CaddyItemDto> GetItem(int caddyId, int itemId)
    {
        Caddy caddy = await GetCaddyOrThrow(caddyId);
        await Refresh(caddy);
        CaddyItem item = FindItem(caddy, itemId);
        return mapper.ToDto(item);
    }

    public async Task<CaddyDto> AddItems(int caddyId, List<CaddyItemCreateDto> dtos)
    {
        Caddy caddy = await GetCaddyOrThrow(caddyId);
        EnsureNotPayed(caddy);

        if (dtos.Count == 0)
        {
            throw new ValidationException("At least one item is required.");
        }

        List<int> bookIds = new List<int>();

        foreach (CaddyItemCreateDto dto in dtos)
        {
            if (bookIds.Contains(dto.BookId))
            {
                throw new ValidationException("The same book appears twice in the request.");
            }

            bookIds.Add(dto.BookId);
        }

        List<Book> foundBooks = await books.GetByIdsAsync(bookIds);
        List<CaddyItem> newItems = new List<CaddyItem>();

        foreach (CaddyItemCreateDto dto in dtos)
        {
            Book? book = FindBook(foundBooks, dto.BookId);

            if (book == null)
            {
                throw new ValidationException("Book " + dto.BookId + " does not exist.");
            }

            if (HasBook(caddy, dto.BookId))
            {
                throw new ConflictException("Book " + dto.BookId + " is already in the caddy, use PUT to change the quantity.");
            }

            CaddyItem item = new CaddyItem();
            item.BookId = book.Id;
            item.Book = book;
            item.Quantity = dto.Quantity;
            newItems.Add(item);
        }

        foreach (CaddyItem item in newItems)
        {
            caddy.Items.Add(item);
        }

        RecalculateAmount(caddy);
        await caddies.SaveChangesAsync();

        return mapper.ToDto(caddy);
    }

    public async Task UpdateItem(int caddyId, int itemId, CaddyItemUpdateDto dto)
    {
        Caddy caddy = await GetCaddyOrThrow(caddyId);
        EnsureNotPayed(caddy);
        CaddyItem item = FindItem(caddy, itemId);

        item.Quantity = dto.Quantity;
        RecalculateAmount(caddy);
        await caddies.SaveChangesAsync();
    }

    public async Task RemoveItem(int caddyId, int itemId)
    {
        Caddy caddy = await GetCaddyOrThrow(caddyId);
        EnsureNotPayed(caddy);
        CaddyItem item = FindItem(caddy, itemId);

        caddy.Items.Remove(item);
        RecalculateAmount(caddy);
        await caddies.SaveChangesAsync();
    }

    private async Task<CaddyDto> Insert(int clientId)
    {
        Caddy caddy = new Caddy();
        caddy.ClientId = clientId;
        caddy.Date = DateTime.Now;
        caddy.Amount = 0;
        caddy.Payed = false;

        await caddies.AddAsync(caddy);
        return mapper.ToDto(caddy);
    }

    private async Task<Caddy> GetCaddyOrThrow(int id)
    {
        Caddy? caddy = await caddies.GetByIdAsync(id);

        if (caddy == null)
        {
            throw new NotFoundException("Caddy " + id + " not found.");
        }

        return caddy;
    }

    private async Task<Client> GetClientOrThrow(int id)
    {
        Client? client = await clients.GetByIdAsync(id);

        if (client == null)
        {
            throw new NotFoundException("Client " + id + " not found.");
        }

        return client;
    }

    private async Task Refresh(Caddy caddy)
    {
        if (caddy.Payed)
        {
            return;
        }

        decimal before = caddy.Amount;
        RecalculateAmount(caddy);

        if (before != caddy.Amount)
        {
            await caddies.SaveChangesAsync();
        }
    }

    private async Task<List<CaddyDto>> RefreshAndMap(List<Caddy> list)
    {
        bool changed = false;

        foreach (Caddy caddy in list)
        {
            if (caddy.Payed == false)
            {
                decimal before = caddy.Amount;
                RecalculateAmount(caddy);

                if (before != caddy.Amount)
                {
                    changed = true;
                }
            }
        }

        if (changed)
        {
            await caddies.SaveChangesAsync();
        }

        List<CaddyDto> result = new List<CaddyDto>();

        foreach (Caddy caddy in list)
        {
            result.Add(mapper.ToDto(caddy));
        }

        return result;
    }

    private static CaddyItem FindItem(Caddy caddy, int itemId)
    {
        foreach (CaddyItem item in caddy.Items)
        {
            if (item.Id == itemId)
            {
                return item;
            }
        }

        throw new NotFoundException("Item " + itemId + " not found in caddy " + caddy.Id + ".");
    }

    private static bool HasBook(Caddy caddy, int bookId)
    {
        foreach (CaddyItem item in caddy.Items)
        {
            if (item.BookId == bookId)
            {
                return true;
            }
        }

        return false;
    }

    private static Book? FindBook(List<Book> list, int bookId)
    {
        foreach (Book book in list)
        {
            if (book.Id == bookId)
            {
                return book;
            }
        }

        return null;
    }

    private static void EnsureNotPayed(Caddy caddy)
    {
        if (caddy.Payed)
        {
            throw new ConflictException("A paid caddy cannot be modified.");
        }
    }

    private static void RecalculateAmount(Caddy caddy)
    {
        decimal total = 0;

        foreach (CaddyItem item in caddy.Items)
        {
            if (item.Book != null)
            {
                total += (decimal)item.Book.Price * item.Quantity;
            }
        }

        caddy.Amount = Math.Round(total, 2);
    }

    private static int CompareLines(CaddyLine first, CaddyLine second)
    {
        return first.BookId.CompareTo(second.BookId);
    }
}