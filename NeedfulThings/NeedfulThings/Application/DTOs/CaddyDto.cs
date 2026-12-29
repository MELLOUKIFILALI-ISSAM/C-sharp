using System.ComponentModel.DataAnnotations;

namespace BookStore.Application.DTOs;

public record CaddyItemDto(int Id, int BookId, string BookTitle, decimal UnitPrice, int Quantity);

public record CaddyDto(int Id, int ClientId, DateTime Date, decimal Amount, bool Payed, List<CaddyItemDto> Items);

public record CaddyCreateDto([param: Range(1, int.MaxValue)] int ClientId);

public record CaddyUpdateDto(bool Payed);

public record CaddyItemCreateDto(
    [param: Range(1, int.MaxValue)] int BookId,
    [param: Range(1, int.MaxValue)] int Quantity);

public record CaddyItemUpdateDto([param: Range(1, int.MaxValue)] int Quantity);