using BookStore.Application.DTOs;
using BookStore.Application.Mappers;
using BookStore.Application.Validators;
using BookStore.Domain.Entities;
using BookStore.Domain.Exceptions;
using BookStore.Domain.Repositories;

namespace BookStore.Application.Services;

public class ClientService
{
    private readonly IClientRepository clients;
    private readonly IBookRepository books;
    private readonly ClientMapper clientMapper;
    private readonly BookMapper bookMapper;

    public ClientService(IClientRepository clients, IBookRepository books, ClientMapper clientMapper, BookMapper bookMapper)
    {
        this.clients = clients;
        this.books = books;
        this.clientMapper = clientMapper;
        this.bookMapper = bookMapper;
    }

    public async Task<List<ClientDto>> GetAll()
    {
        List<Client> list = await clients.GetAllAsync();
        List<ClientDto> result = new List<ClientDto>();

        foreach (Client client in list)
        {
            result.Add(clientMapper.ToDto(client));
        }

        return result;
    }

    public async Task<ClientDto> GetById(int id)
    {
        Client client = await GetClientOrThrow(id);
        return clientMapper.ToDto(client);
    }

    public async Task<ClientDto> Create(ClientInputDto dto)
    {
        Client client = new Client();
        await Fill(client, dto, null);
        await clients.AddAsync(client);
        return clientMapper.ToDto(client);
    }

    public async Task Update(int id, ClientInputDto dto)
    {
        Client client = await GetClientOrThrow(id);
        await Fill(client, dto, id);
        await clients.SaveChangesAsync();
    }

    public async Task Delete(int id)
    {
        Client client = await GetClientOrThrow(id);

        bool hasCaddies = await clients.HasCaddiesAsync(id);
        if (hasCaddies)
        {
            throw new ConflictException("The client still owns caddies.");
        }

        await clients.DeleteAsync(client);
    }

    public async Task<List<BookDto>> GetPurchasedBooks(int id)
    {
        await GetClientOrThrow(id);

        List<Book> list = await books.GetPurchasedByClientAsync(id);
        List<BookDto> result = new List<BookDto>();

        foreach (Book book in list)
        {
            result.Add(bookMapper.ToDto(book));
        }

        return result;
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

    private async Task Fill(Client client, ClientInputDto dto, int? excludedClientId)
    {
        string lastName = StringRules.Required(dto.LastName, "LastName");
        string firstName = StringRules.Required(dto.FirstName, "FirstName");
        string email = StringRules.Required(dto.Email, "Email");
        string address = StringRules.Required(dto.Address, "Address");
        string postalCode = StringRules.Required(dto.PostalCode, "PostalCode");
        string city = StringRules.Required(dto.City, "City");
        string country = StringRules.Required(dto.Country, "Country");

        bool emailExists = await clients.EmailExistsAsync(email, excludedClientId);
        if (emailExists)
        {
            throw new ConflictException("Email " + email + " is already used.");
        }

        client.LastName = lastName;
        client.FirstName = firstName;
        client.Email = email;
        client.Address = address;
        client.PostalCode = postalCode;
        client.City = city;
        client.Country = country;
        client.Phone = StringRules.Optional(dto.Phone);
    }
}