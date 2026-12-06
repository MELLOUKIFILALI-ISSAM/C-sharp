using System.ComponentModel.DataAnnotations;

namespace BookStore.Application.DTOs;

public record AuthorDto(int Id, string LastName, string FirstName, DateOnly BirthDate);

public record AuthorInputDto(
    [property: Required, StringLength(50)] string LastName,
    [property: Required, StringLength(50)] string FirstName,
    DateOnly BirthDate);