using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PalidArt.Admin.BL.Services.Abstracts.Internal;

namespace PalidArt.Admin.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ContactsController : ControllerBase
{
    private readonly IContactService _contactService;

    public ContactsController(IContactService contactService)
    {
        _contactService = contactService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
     [FromQuery] int page = 1,
     [FromQuery] int size = 10,
     CancellationToken cancellationToken = default)
    {
        var result = await _contactService.GetAllAsync(page, size, cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _contactService.GetByIdAsync(id, cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var result = await _contactService.DeleteAsync(id, cancellationToken);
        return StatusCode(result.StatusCode, result);
    }
}