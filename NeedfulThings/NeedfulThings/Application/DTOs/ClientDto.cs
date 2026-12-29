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
    [param: Required, StringLength(50)] string LastName,
    [param: Required, StringLength(50)] string FirstName,
    [param: Required, EmailAddress, StringLength(254)] string Email,
    [param: Required, StringLength(200)] string Address,
    [param: Required, StringLength(20)] string PostalCode,
    [param: Required, StringLength(100)] string City,
    [param: Required, StringLength(100)] string Country,
    [param: StringLength(30)] string? Phone);