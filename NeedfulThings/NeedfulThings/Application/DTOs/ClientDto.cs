using System.ComponentModel.DataAnnotations;

namespace BookStore.Application.DTOs;

public record ClientDto(
    int Id,
    string LastName,
    string FirstName,
    string Email,
    string Address,
    string PostalCode,
    string City,
    string Country,
    string? Phone);

public record ClientInputDto(
    [property: Required, StringLength(50)] string LastName,
    [property: Required, StringLength(50)] string FirstName,
    [property: Required, EmailAddress, StringLength(254)] string Email,
    [property: Required, StringLength(200)] string Address,
    [property: Required, StringLength(20)] string PostalCode,
    [property: Required, StringLength(100)] string City,
    [property: Required, StringLength(100)] string Country,
    [property: StringLength(30)] string? Phone);