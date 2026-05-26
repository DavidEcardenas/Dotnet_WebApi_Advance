using FluentValidation;
using MyVaccine.WebApi.Dtos.FamilyGroup;

namespace MyVaccine.WebApi.Validators;

public class FamilyGroupRequestDtoValidator : AbstractValidator<FamilyGroupRequestDto>
{
    public FamilyGroupRequestDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre del grupo familiar es requerido")
            .MaximumLength(100).WithMessage("El nombre no puede exceder los 100 caracteres");
    }
}