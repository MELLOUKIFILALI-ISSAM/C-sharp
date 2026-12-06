using BookStore.Application.DTOs;
using BookStore.Application.Services;
using BookStore.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.Presentation.Controllers;

[ApiController]
[Route("api/authors")]
public class AuthorsController : ControllerBase
{
    private readonly AuthorService service;

    public AuthorsController(AuthorService service)
    {
        this.service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        List<AuthorDto> result = await service.GetAll();
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        try
        {
            AuthorDto result = await service.GetById(id);
            return Ok(result);
        }
        catch (NotFoundException exception)
        {
            return NotFound(exception.Message);
        }
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] AuthorInputDto dto)
    {
        try
        {
            AuthorDto created = await service.Create(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (ValidationException exception)
        {
            return BadRequest(exception.Message);
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Put(int id, [FromBody] AuthorInputDto dto)
    {
        try
        {
            await service.Update(id, dto);
            return NoContent();
        }
        catch (NotFoundException exception)
        {
            return NotFound(exception.Message);
        }
        catch (ValidationException exception)
        {
            return BadRequest(exception.Message);
        }
    }

    [HttpGet("{id}/books")]
    public async Task<IActionResult> GetBooks(int id)
    {
        try
        {
            List<BookDto> result = await service.GetBooks(id);
            return Ok(result);
        }
        catch (NotFoundException exception)
        {
            return NotFound(exception.Message);
        }
    }
}