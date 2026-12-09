using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PalidArt.Admin.BL.DTOs.Testimonial;
public record TestimonialGetAllDto
{
    public Guid Id { get; init; }
    public string FullName { get; init; } = string.Empty;
    public string City { get; init; } = string.Empty;
    public string Comment { get; init; } = string.Empty;
    public int Rating { get; init; }
    public string Initials { get; init; } = string.Empty;
}
