using System.ComponentModel.DataAnnotations;

namespace BookStore.Application.DTOs;

public record AuthorDto(int Id, string LastName, string FirstName, DateOnly BirthDate);

public record AuthorInputDto(
    [param: Required, StringLength(50)] string LastName,
    [param: Required, StringLength(50)] string FirstName,
    DateOnly BirthDate);