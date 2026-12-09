using FluentValidation;
using PalidArt.Admin.BL.DTOs.TeamMember;

namespace PalidArt.Admin.BL.Validators.TeamMember;

public class TeamMemberCreateDtoValidator : AbstractValidator<TeamMemberCreateDto>
{
    public TeamMemberCreateDtoValidator()
    {
        RuleFor(x => x.FullName)
            .NotEmpty().WithMessage("Ad Soyad boş ola bilməz")
            .MaximumLength(100).WithMessage("Ad Soyad 100 simvoldan çox ola bilməz");

        RuleFor(x => x.Position)
            .NotEmpty().WithMessage("Vəzifə boş ola bilməz")
            .MaximumLength(150).WithMessage("Vəzifə 150 simvoldan çox ola bilməz");

        RuleFor(x => x.Image)
            .NotNull().WithMessage("Şəkil mütləq seçilməlidir");
    }
}
