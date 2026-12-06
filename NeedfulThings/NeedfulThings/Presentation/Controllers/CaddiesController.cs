using BookStore.Application.DTOs;
using BookStore.Application.Services;
using BookStore.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.Presentation.Controllers;

[ApiController]
[Route("api/caddies")]
public class CaddiesController : ControllerBase
{
    private readonly CaddyService service;

    public CaddiesController(CaddyService service)
    {
        this.service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] int? clientId,
        [FromQuery(Name = "from")] DateOnly? fromDate,
        [FromQuery(Name = "to")] DateOnly? toDate,
        [FromQuery] bool? payed)
    {
        try
        {
            List<CaddyDto> result = await service.GetAll(clientId, fromDate, toDate, payed);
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
            CaddyDto result = await service.GetById(id);
            return Ok(result);
        }
        catch (NotFoundException exception)
        {
            return NotFound(exception.Message);
        }
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] CaddyCreateDto dto)
    {
        try
        {
            CaddyDto created = await service.CreateFromBody(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (ValidationException exception)
        {
            return BadRequest(exception.Message);
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Put(int id, [FromBody] CaddyUpdateDto dto)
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
            await service.Delete(id);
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

    [HttpGet("{id}/client")]
    public async Task<IActionResult> GetClient(int id)
    {
        try
        {
            ClientDto result = await service.GetClient(id);
            return Ok(result);
        }
        catch (NotFoundException exception)
        {
            return NotFound(exception.Message);
        }
    }

    [HttpGet("{id}/items")]
    public async Task<IActionResult> GetItems(int id)
    {
        try
        {
            List<CaddyItemDto> result = await service.GetItems(id);
            return Ok(result);
        }
        catch (NotFoundException exception)
        {
            return NotFound(exception.Message);
        }
    }

    [HttpPost("{id}/items")]
    public async Task<IActionResult> PostItems(int id, [FromBody] List<CaddyItemCreateDto> items)
    {
        try
        {
            CaddyDto result = await service.AddItems(id, items);
            return CreatedAtAction(nameof(GetById), new { id }, result);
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

    [HttpGet("{id}/items/{itemId}")]
    public async Task<IActionResult> GetItem(int id, int itemId)
    {
        try
        {
            CaddyItemDto result = await service.GetItem(id, itemId);
            return Ok(result);
        }
        catch (NotFoundException exception)
        {
            return NotFound(exception.Message);
        }
    }

    [HttpPut("{id}/items/{itemId}")]
    public async Task<IActionResult> PutItem(int id, int itemId, [FromBody] CaddyItemUpdateDto dto)
    {
        try
        {
            await service.UpdateItem(id, itemId, dto);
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

    [HttpDelete("{id}/items/{itemId}")]
    public async Task<IActionResult> DeleteItem(int id, int itemId)
    {
        try
        {
            await service.RemoveItem(id, itemId);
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
}