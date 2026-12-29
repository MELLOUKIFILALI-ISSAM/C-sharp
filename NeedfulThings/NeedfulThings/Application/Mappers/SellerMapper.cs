using BookStore.Application.DTOs;
using BookStore.Domain.Entities;
using Riok.Mapperly.Abstractions;

namespace BookStore.Application.Mappers;

[Mapper]
public partial class SellerMapper
{
    public partial SellerDto ToDto(Seller entity);
    public partial Seller ToEntity(SellerInputDto dto);

    [MapProperty("Book.Title", nameof(SellerBookDto.BookTitle))]
    public partial SellerBookDto ToDto(SellerItem item);

    [MapProperty("Seller.Name", nameof(BookSellerDto.SellerName))]
    [MapProperty("Seller.Vat", nameof(BookSellerDto.Vat))]
    public partial BookSellerDto ToBookSellerDto(SellerItem item);
}