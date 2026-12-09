using FluentValidation;
using PalidArt.Admin.BL.DTOs.Slider;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PalidArt.Admin.BL.Validators.Slider
{
    public class SliderCreateDtoValidator :AbstractValidator<SliderCreateDto>
    {
        public SliderCreateDtoValidator()
        {
            RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title boş ola bilməz")
            .MaximumLength(100).WithMessage("Title 100 simvoldan çox ola bilməz");

            RuleFor(x => x.Subtitle)
                .NotEmpty().WithMessage("Subtitle boş ola bilməz")
                .MaximumLength(250).WithMessage("Subtitle 250 simvoldan çox ola bilməz");

            RuleFor(x => x.Image)
                .NotNull().WithMessage("Şəkil mütləq seçilməlidir");
        }

    }
}
