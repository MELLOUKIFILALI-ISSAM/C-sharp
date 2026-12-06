using BookStore.Application.DTOs;
using BookStore.Domain.Entities;
using Riok.Mapperly.Abstractions;

namespace BookStore.Application.Mappers;

[Mapper]
public partial class AuthorMapper
{
    public partial AuthorDto ToDto(Author entity);
}