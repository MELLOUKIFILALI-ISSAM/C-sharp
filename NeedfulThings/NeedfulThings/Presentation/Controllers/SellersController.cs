using BookStore.Application.DTOs;
using BookStore.Application.Services;
using BookStore.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.Presentation.Controllers;

[ApiController]
[Route("api/sellers")]
public class SellersController : ControllerBase
{
    private readonly SellerService service;

    public SellersController(SellerService service)
    {
        this.service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        List<SellerDto> result = await service.GetAll();
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        try
        {
            SellerDto result = await service.GetById(id);
            return Ok(result);
        }
        catch (NotFoundException exception)
        {
            return NotFound(exception.Message);
        }
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] SellerInputDto dto)
    {
        try
        {
            SellerDto created = await service.Create(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (ValidationException exception)
        {
            return BadRequest(exception.Message);
        }
        catch (ConflictException exception)
        {
            return Conflict(exception.Message);
        }
    }

    [HttpGet("{id}/books")]
    public async Task<IActionResult> GetBooks(int id)
    {
        try
        {
            List<SellerBookDto> result = await service.GetBooks(id);
            return Ok(result);
        }
        catch (NotFoundException exception)
        {
            return NotFound(exception.Message);
        }
    }

    [HttpPost("{id}/books")]
    public async Task<IActionResult> PostBook(int id, [FromBody] SellerBookCreateDto dto)
    {
        try
        {
            SellerBookDto created = await service.AddBook(id, dto);
            return CreatedAtAction(nameof(GetBooks), new { id }, created);
        }
        catch (NotFoundException exception)
        {
            return NotFound(exception.Message);
        }
        catch (ValidationException exception)
        {
            return BadRequest(exception.Message);
        }
        catch (ConflictException exception)
        {
            return Conflict(exception.Message);
        }
    }

    [HttpPut("{id}/books/{bookId}")]
    public async Task<IActionResult> PutBook(int id, int bookId, [FromBody] SellerBookUpdateDto dto)
    {
        try
        {
            await service.UpdateBook(id, bookId, dto);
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

    [HttpDelete("{id}/books/{bookId}")]
    public async Task<IActionResult> DeleteBook(int id, int bookId)
    {
        try
        {
            await service.RemoveBook(id, bookId);
            return NoContent();
        }
        catch (NotFoundException exception)
        {
            return NotFound(exception.Message);
        }
    }
}