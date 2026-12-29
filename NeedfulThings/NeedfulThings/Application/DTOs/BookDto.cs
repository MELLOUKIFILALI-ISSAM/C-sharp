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
    [param: Range(1, int.MaxValue)] int AuthorId,
    [param: Range(1, int.MaxValue)] int SubjectId,
    [param: Required, StringLength(200)] string Title,
    [param: Required] string Isbn,
    [param: Range(1, int.MaxValue)] int PageCount,
    [param: Range(0, int.MaxValue)] int StockQuantity,
    decimal Price,
    int PublishYear);