using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using PalidArt.Admin.BL.DTOs.ContactInfoGet;
using PalidArt.Admin.BL.Services.Abstracts.Internal;

namespace PalidArt.Admin.API.Controllers;
[Route("api/[controller]")]
[ApiController]
[EnableRateLimiting("PerIpPolicy")]
public class ContactInfosController : ControllerBase
{
    private readonly IContactInfoService _contactInfoService;

    public ContactInfosController(IContactInfoService contactInfoService)
    {
        _contactInfoService = contactInfoService;
    }

    [HttpGet("contact-info")]
    public async Task<IActionResult> GetContactInfo()
    {
        var response = await _contactInfoService.GetContactInfoAsync();
        return Ok(response);
    }

    [HttpPut("contact-info")]
    public async Task<IActionResult> UpdateContactInfo([FromBody] ContactInfoPutDTO contactInfoUpdateDTO)
    {
        var response = await _contactInfoService.UpdateContactInfoAsync(contactInfoUpdateDTO);
        return Ok(response);
    }
}

