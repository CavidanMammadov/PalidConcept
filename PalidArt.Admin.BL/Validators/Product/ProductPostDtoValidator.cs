using FluentValidation;
using PalidArt.Admin.BL.DTOs.Product;

namespace PalidArt.Admin.BL.Validators.Product
{
    public class ProductPostDtoValidator :AbstractValidator<ProductPostDTO>
    {
        public ProductPostDtoValidator()
        {
            RuleFor(x => x.Name)
           .NotEmpty().WithMessage("Ad boş ola bilməz.")
           .MaximumLength(200).WithMessage("Ad 200 simvoldan uzun ola bilməz.");

            RuleFor(x => x.Description)
                .MaximumLength(1000).WithMessage("Təsvir 1000 simvoldan uzun ola bilməz.")
                .When(x => x.Description != null);

            RuleFor(x => x.Price)
                .GreaterThan(0).WithMessage("Qiymət 0-dan böyük olmalıdır.");

            RuleFor(x => x.DiscountedPrice)
                .GreaterThan(0).WithMessage("Endirimli qiymət 0-dan böyük olmalıdır.")
                .LessThan(x => x.Price).WithMessage("Endirimli qiymət əsas qiymətdən aşağı olmalıdır.")
                .When(x => x.DiscountedPrice.HasValue);

            RuleFor(x => x.CategoryId)
                .NotEmpty().WithMessage("Kateqoriya seçilməlidir.");
        }
    }
}
