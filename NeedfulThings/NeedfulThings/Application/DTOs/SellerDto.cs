using System.ComponentModel.DataAnnotations;

namespace BookStore.Application.DTOs;

public record SellerDto(int Id, string Name, string Vat);

public record SellerInputDto(
    [param: Required, StringLength(100)] string Name,
    [param: Required, StringLength(30)] string Vat);

public record SellerBookDto(int SellerId, int BookId, string BookTitle, int QuantityInStock, decimal Price);

public record BookSellerDto(int SellerId, string SellerName, string Vat, int QuantityInStock, decimal Price);

public record SellerBookCreateDto(
    [param: Range(1, int.MaxValue)] int BookId,
    [param: Range(0, int.MaxValue)] int QuantityInStock,
    decimal? Price);

public record SellerBookUpdateDto(
    [param: Range(0, int.MaxValue)] int QuantityInStock,
    decimal? Price);