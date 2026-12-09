using FluentValidation;
using PalidArt.Admin.BL.DTOs.Room;

namespace PalidArt.Admin.BL.Validators.Room;

public class RoomCreateDtoValidator : AbstractValidator<RoomCreateDto>
{
    public RoomCreateDtoValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Description).MaximumLength(1000);
        RuleFor(x => x.Image).NotNull();
        RuleFor(x => x.DisplayOrder).GreaterThanOrEqualTo(0);
    }
}

public class RoomUpdateDtoValidator : AbstractValidator<RoomUpdateDto>
{
    public RoomUpdateDtoValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Description).MaximumLength(1000);
        RuleFor(x => x.DisplayOrder).GreaterThanOrEqualTo(0);
    }
}

public class RoomImageCreateDtoValidator : AbstractValidator<RoomImageCreateDto>
{
    public RoomImageCreateDtoValidator()
    {
        RuleFor(x => x.Image).NotNull();
        RuleFor(x => x.DisplayOrder).GreaterThanOrEqualTo(0);
    }
}

public class RoomImageUpdateDtoValidator : AbstractValidator<RoomImageUpdateDto>
{
    public RoomImageUpdateDtoValidator() => RuleFor(x => x.DisplayOrder).GreaterThanOrEqualTo(0);
}

public class RoomHotspotCreateDtoValidator : AbstractValidator<RoomHotspotCreateDto>
{
    public RoomHotspotCreateDtoValidator()
    {
        RuleFor(x => x.ProductId).NotEmpty();
        RuleFor(x => x.Label).NotEmpty().MaximumLength(100);
        RuleFor(x => x.X).InclusiveBetween(0, 100);
        RuleFor(x => x.Y).InclusiveBetween(0, 100);
        RuleFor(x => x.Description).MaximumLength(500);
    }
}

public class RoomHotspotUpdateDtoValidator : AbstractValidator<RoomHotspotUpdateDto>
{
    public RoomHotspotUpdateDtoValidator()
    {
        RuleFor(x => x.ProductId).NotEmpty();
        RuleFor(x => x.Label).NotEmpty().MaximumLength(100);
        RuleFor(x => x.X).InclusiveBetween(0, 100);
        RuleFor(x => x.Y).InclusiveBetween(0, 100);
        RuleFor(x => x.Description).MaximumLength(500);
    }
}
