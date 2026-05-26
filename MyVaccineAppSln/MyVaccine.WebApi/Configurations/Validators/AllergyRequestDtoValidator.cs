using FluentValidation;
using MyVaccine.WebApi.Dtos.Allergy;

namespace MyVaccine.WebApi.Validators
{
    public class AllergyRequestDtoValidator : AbstractValidator<AllergyRequestDto>
    {
        public AllergyRequestDtoValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("El nombre de la alergia es requerido")
                .MaximumLength(100).WithMessage("El nombre no puede exceder los 100 caracteres");

            RuleFor(x => x.UserId)
                .GreaterThan(0).WithMessage("UserId debe ser mayor que 0");
        }
    }
}