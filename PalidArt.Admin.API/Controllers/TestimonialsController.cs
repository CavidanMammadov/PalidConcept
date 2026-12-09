using Microsoft.AspNetCore.Mvc;
using PalidArt.Admin.BL.Services.Abstracts.Internal;

namespace PalidArt.Admin.API.Controllers;
[Route("api/[controller]")]
[ApiController]
public class TestimonialsController : ControllerBase
{
    private readonly ITestimonialService _testimonialService;

    public TestimonialsController(ITestimonialService testimonialService)
    {
        _testimonialService = testimonialService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var testimonials = await _testimonialService.GetAllTestimonialsAsync();
        return Ok(testimonials);
    }

    [HttpDelete]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken = default)
    {
        await _testimonialService.DeleteAsync(id, cancellationToken);
        return Ok("Deleted");
    }
}