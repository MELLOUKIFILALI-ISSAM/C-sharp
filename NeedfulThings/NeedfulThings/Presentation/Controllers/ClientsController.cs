using BookStore.Application.DTOs;
using BookStore.Application.Services;
using BookStore.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.Presentation.Controllers;

[ApiController]
[Route("api/clients")]
public class ClientsController : ControllerBase
{
    private readonly ClientService clientService;
    private readonly CaddyService caddyService;

    public ClientsController(ClientService clientService, CaddyService caddyService)
    {
        this.clientService = clientService;
        this.caddyService = caddyService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        List<ClientDto> result = await clientService.GetAll();
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        try
        {
            ClientDto result = await clientService.GetById(id);
            return Ok(result);
        }
        catch (NotFoundException exception)
        {
            return NotFound(exception.Message);
        }
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] ClientInputDto dto)
    {
        try
        {
            ClientDto created = await clientService.Create(dto);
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
    public async Task<IActionResult> Put(int id, [FromBody] ClientInputDto dto)
    {
        try
        {
            await clientService.Update(id, dto);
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
            await clientService.Delete(id);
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

    [HttpGet("{id}/caddies")]
    public async Task<IActionResult> GetCaddies(
        int id,
        [FromQuery(Name = "from")] DateOnly? fromDate,
        [FromQuery(Name = "to")] DateOnly? toDate,
        [FromQuery] bool? payed)
    {
        try
        {
            List<CaddyDto> result = await caddyService.GetByClient(id, fromDate, toDate, payed);
            return Ok(result);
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

    [HttpPost("{id}/caddies")]
    public async Task<IActionResult> PostCaddy(int id)
    {
        try
        {
            CaddyDto created = await caddyService.CreateForClient(id);
            return CreatedAtAction(nameof(CaddiesController.GetById), "Caddies", new { id = created.Id }, created);
        }
        catch (NotFoundException exception)
        {
            return NotFound(exception.Message);
        }
    }

    [HttpGet("{id}/books")]
    public async Task<IActionResult> GetBooks(int id)
    {
        try
        {
            List<BookDto> result = await clientService.GetPurchasedBooks(id);
            return Ok(result);
        }
        catch (NotFoundException exception)
        {
            return NotFound(exception.Message);
        }
    }
}