using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Web_API_for_Contacts_2._0.Dtos;
using Web_API_for_Contacts_2._0.Services;

namespace Web_API_for_Contacts_2._0.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class PersonController(IPersonService personService) : ControllerBase
{
    private readonly IPersonService _personService = personService;

    [HttpGet]
    public async Task<ActionResult<PagedResult<PersonDto>>> GetPersons(
        int? countryId,
        int? professionId,
        int? hobbyId,
        string? searchTerm,
        string? sortBy = null,
        bool sortDescending = false,
        int pageNumber = 1,
        int pageSize = 10,
        CancellationToken ct = default)
    {
        var userId = GetCurrentUserId();
        var result = await _personService.GetAllAsync(
            userId,
            countryId,
            professionId,
            hobbyId,
            searchTerm,
            sortBy,
            sortDescending,
            pageNumber,
            pageSize,
            ct);

        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<PersonDto>> GetPersonById(int id, CancellationToken ct)
    {
        var userId = GetCurrentUserId();
        var personDto = await _personService.GetByIdAsync(id, userId, ct);

        if (personDto is null)
            return NotFound(new { message = $"No person found with ID = {id}" });

        return Ok(personDto);
    }

    [HttpPost]
    public async Task<IActionResult> CreatePerson([FromBody] CreateUpdatePersonDto input, CancellationToken ct)
    {
        var userId = GetCurrentUserId();
        var (personDto, errors) = await _personService.CreateAsync(userId, input, ct);

        if (errors.Count > 0)
            return NotFound(new { messages = errors });

        return CreatedAtAction(nameof(GetPersonById), new { id = personDto!.Id }, personDto);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdatePerson(int id, [FromBody] CreateUpdatePersonDto input, CancellationToken ct)
    {
        var userId = GetCurrentUserId();
        var (personDto, errors) = await _personService.UpdateAsync(id, userId, input, ct);

        if (errors.Count > 0)
            return NotFound(new { messages = errors });

        if (personDto is null)
            return NotFound(new { message = $"No person found with ID = {id}" });

        return Ok(personDto);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletePerson(int id, CancellationToken ct)
    {
        var userId = GetCurrentUserId();
        var deleted = await _personService.DeleteAsync(id, userId, ct);

        if (!deleted)
            return NotFound(new { message = $"No person found with Id {id}." });

        return NoContent();
    }

    private int GetCurrentUserId()
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdClaim, out var userId))
            throw new UnauthorizedAccessException("Invalid or missing user identifier claim.");

        return userId;
    }
}