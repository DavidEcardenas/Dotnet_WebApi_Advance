using FluentValidation;
using MyVaccine.WebApi.Dtos.Vaccine;

namespace MyVaccine.WebApi.Validators
{
    public class VaccineRequestDtoValidator : AbstractValidator<VaccineRequestDto>
    {
        public VaccineRequestDtoValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("El nombre de la vacuna es requerido")
                .MaximumLength(200).WithMessage("El nombre no puede exceder los 200 caracteres");
        }
    }
}