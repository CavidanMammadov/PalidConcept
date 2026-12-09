using FluentValidation;
using PalidArt.Admin.BL.DTOs.Blog;

namespace PalidArt.Admin.BL.Validators.Blog
{
    public class BlogUpdateDtoValidator : AbstractValidator<BlogUpdateDto>
    {
        public BlogUpdateDtoValidator()
        {
            RuleFor(x => x.Title).NotEmpty().WithMessage("Title bosh olmamalidir")
                .MaximumLength(1024);
            RuleFor(x => x.Subtitle).NotEmpty().WithMessage("Subtitle bosh ola bilmez")
                .MaximumLength(1024);
            RuleFor(x => x.Description).NotEmpty().WithMessage("Description bosh ola bilmez");
            RuleFor(x => x.Image).NotEmpty().WithMessage("Image bosh ola bilmez");
        }
    }
}
