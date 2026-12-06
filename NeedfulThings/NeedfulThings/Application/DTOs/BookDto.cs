using System.ComponentModel.DataAnnotations;

namespace BookStore.Application.DTOs;

public record BookDto(
    int Id,
    int AuthorId,
    int SubjectId,
    string Title,
    string Isbn,
    int PageCount,
    int StockQuantity,
    decimal Price,
    int PublishYear);

public record BookInputDto(
    [property: Range(1, int.MaxValue)] int AuthorId,
    [property: Range(1, int.MaxValue)] int SubjectId,
    [property: Required, StringLength(200)] string Title,
    [property: Required] string Isbn,
    [property: Range(1, int.MaxValue)] int PageCount,
    [property: Range(0, int.MaxValue)] int StockQuantity,
    decimal Price,
    int PublishYear);