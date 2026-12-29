using BookStore.Application.DTOs;
using BookStore.Domain.Entities;
using Riok.Mapperly.Abstractions;

namespace BookStore.Application.Mappers;

[Mapper]
public partial class BookMapper
{
    public partial BookDto ToDto(Book entity);
}