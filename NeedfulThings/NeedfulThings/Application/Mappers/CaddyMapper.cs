using BookStore.Application.DTOs;
using BookStore.Domain.Entities;
using Riok.Mapperly.Abstractions;

namespace BookStore.Application.Mappers;

[Mapper]
public partial class CaddyMapper
{
    public partial CaddyDto ToDto(Caddy entity);

    [MapProperty("Book.Title", nameof(CaddyItemDto.BookTitle))]
    [MapProperty("Book.Price", nameof(CaddyItemDto.UnitPrice))]
    public partial CaddyItemDto ToDto(CaddyItem item);
}