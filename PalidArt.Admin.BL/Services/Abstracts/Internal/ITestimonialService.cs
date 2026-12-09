using PalidArt.Admin.BL.DTOs.Testimonial;

namespace PalidArt.Admin.BL.Services.Abstracts.Internal;
public interface ITestimonialService
{
    Task<List<TestimonialGetAllDto>> GetAllTestimonialsAsync();
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    
}

