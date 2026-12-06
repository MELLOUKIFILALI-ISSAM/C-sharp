using BookStore.Application.DTOs;
using BookStore.Application.Services;
using BookStore.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.Presentation.Controllers;

[ApiController]
[Route("api/subjects")]
public class SubjectsController : ControllerBase
{
    private readonly SubjectService service;

    public SubjectsController(SubjectService service)
    {
        this.service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        List<SubjectDto> result = await service.GetAll();
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        try
        {
            SubjectDto result = await service.GetById(id);
            return Ok(result);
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
            List<BookDto> result = await service.GetBooks(id);
            return Ok(result);
        }
        catch (NotFoundException exception)
        {
            return NotFound(exception.Message);
        }
    }
}