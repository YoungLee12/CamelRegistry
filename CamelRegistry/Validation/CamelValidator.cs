using FluentValidation;
using CamelRegistry.Models;

namespace CamelRegistry.Validation;

public class CamelValidator : AbstractValidator<Camel>
{
    public CamelValidator()
    {
        RuleFor(camel => camel.Name)
            .NotEmpty().WithMessage("A teve nevét kötelező megadni!");

        RuleFor(camel => camel.HumpCount)
            .InclusiveBetween(1, 2).WithMessage("A púpok száma csak 1 vagy 2 lehet.");
    }
}