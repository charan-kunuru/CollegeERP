using CollegeERP.Application.Departments.DTOs;
using FluentValidation;

namespace CollegeERP.Application.Departments.Validators;

public class UpdateDepartmentValidator
    : AbstractValidator<UpdateDepartmentDto>
{
    public UpdateDepartmentValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0);

        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.Code)
            .NotEmpty()
            .MaximumLength(20);

        RuleFor(x => x.Code)
            .Matches("^[A-Za-z0-9]+$")
            .WithMessage("Department code must contain only letters and numbers.");
    }
}