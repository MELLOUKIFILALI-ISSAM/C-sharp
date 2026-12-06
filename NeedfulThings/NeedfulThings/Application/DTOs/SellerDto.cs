using System.ComponentModel.DataAnnotations;

namespace BookStore.Application.DTOs;

public record SellerDto(int Id, string Name, string Vat);

public record SellerInputDto(
    [property: Required, StringLength(100)] string Name,
    [property: Required, StringLength(30)] string Vat);

public record SellerBookDto(int SellerId, int BookId, string BookTitle, int QuantityInStock, decimal Price);

public record BookSellerDto(int SellerId, string SellerName, string Vat, int QuantityInStock, decimal Price);

public record SellerBookCreateDto(
    [property: Range(1, int.MaxValue)] int BookId,
    [property: Range(0, int.MaxValue)] int QuantityInStock,
    decimal Price);

public record SellerBookUpdateDto(
    [property: Range(0, int.MaxValue)] int QuantityInStock,
    decimal Price);