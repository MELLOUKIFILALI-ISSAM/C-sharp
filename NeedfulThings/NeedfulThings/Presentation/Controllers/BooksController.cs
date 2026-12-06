using BookStore.Application.DTOs;
using BookStore.Application.Services;
using BookStore.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.Presentation.Controllers;

[ApiController]
[Route("api/books")]
public class BooksController : ControllerBase
{
    private readonly BookService bookService;
    private readonly CaddyService caddyService;
    private readonly SellerService sellerService;

    public BooksController(BookService bookService, CaddyService caddyService, SellerService sellerService)
    {
        this.bookService = bookService;
        this.caddyService = caddyService;
        this.sellerService = sellerService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] int? authorId,
        [FromQuery] int? subjectId,
        [FromQuery] decimal? minPrice,
        [FromQuery] decimal? maxPrice,
        [FromQuery] bool? inStock)
    {
        try
        {
            List<BookDto> result = await bookService.GetAll(authorId, subjectId, minPrice, maxPrice, inStock);
            return Ok(result);
        }
        catch (ValidationException exception)
        {
            return BadRequest(exception.Message);
        }
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        try
        {
            BookDto result = await bookService.GetById(id);
            return Ok(result);
        }
        catch (NotFoundException exception)
        {
            return NotFound(exception.Message);
        }
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] BookInputDto dto)
    {
        try
        {
            BookDto created = await bookService.Create(dto);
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

    [HttpPut("{id}")]
    public async Task<IActionResult> Put(int id, [FromBody] BookInputDto dto)
    {
        try
        {
            await bookService.Update(id, dto);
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
        catch (ConflictException exception)
        {
            return Conflict(exception.Message);
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await bookService.Delete(id);
            return NoContent();
        }
        catch (NotFoundException exception)
        {
            return NotFound(exception.Message);
        }
        catch (ConflictException exception)
        {
            return Conflict(exception.Message);
        }
    }

    [HttpGet("{id}/subject")]
    public async Task<IActionResult> GetSubject(int id)
    {
        try
        {
            SubjectDto result = await bookService.GetSubject(id);
            return Ok(result);
        }
        catch (NotFoundException exception)
        {
            return NotFound(exception.Message);
        }
    }

    [HttpPut("{id}/subject/{subjectId}")]
    public async Task<IActionResult> ChangeSubject(int id, int subjectId)
    {
        try
        {
            await bookService.ChangeSubject(id, subjectId);
            return NoContent();
        }
        catch (NotFoundException exception)
        {
            return NotFound(exception.Message);
        }
    }

    [HttpGet("{id}/author")]
    public async Task<IActionResult> GetAuthor(int id)
    {
        try
        {
            AuthorDto result = await bookService.GetAuthor(id);
            return Ok(result);
        }
        catch (NotFoundException exception)
        {
            return NotFound(exception.Message);
        }
    }

    [HttpPut("{id}/author/{authorId}")]
    public async Task<IActionResult> ChangeAuthor(int id, int authorId)
    {
        try
        {
            await bookService.ChangeAuthor(id, authorId);
            return NoContent();
        }
        catch (NotFoundException exception)
        {
            return NotFound(exception.Message);
        }
    }

    [HttpGet("{id}/caddies")]
    public async Task<IActionResult> GetCaddies(int id)
    {
        try
        {
            List<CaddyDto> result = await caddyService.GetByBook(id);
            return Ok(result);
        }
        catch (NotFoundException exception)
        {
            return NotFound(exception.Message);
        }
    }

    [HttpGet("{id}/sellers")]
    public async Task<IActionResult> GetSellers(int id)
    {
        try
        {
            List<BookSellerDto> result = await sellerService.GetSellersOfBook(id);
            return Ok(result);
        }
        catch (NotFoundException exception)
        {
            return NotFound(exception.Message);
        }
    }
}