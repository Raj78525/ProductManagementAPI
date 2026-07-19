using Application.DTOs;
using FluentValidation;

namespace Application.Validators;

public class ProductRequestDtoValidator : AbstractValidator<ProductRequestDto>
{
    public ProductRequestDtoValidator()
    {
        RuleFor(x => x.ProductName).NotEmpty().MaximumLength(255);
    }
}
