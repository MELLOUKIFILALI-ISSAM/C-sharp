using BookStore.Application.DTOs;
using BookStore.Domain.Entities;
using Riok.Mapperly.Abstractions;

namespace BookStore.Application.Mappers;

[Mapper]
public partial class ClientMapper
{
    public partial ClientDto ToDto(Client entity);
    public partial Client ToEntity(ClientInputDto dto);
    public partial void ToEntity(ClientInputDto dto, Client entity);
}