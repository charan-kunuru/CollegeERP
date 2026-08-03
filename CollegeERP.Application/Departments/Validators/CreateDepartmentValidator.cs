using CollegeERP.Application.Departments.DTOs;
using FluentValidation;

namespace CollegeERP.Application.Departments.Validators;

public class CreateDepartmentValidator
    : AbstractValidator<CreateDepartmentDto>
{
    public CreateDepartmentValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Department name is required.")
            .MaximumLength(100)
            .WithMessage("Department name cannot exceed 100 characters.");

        RuleFor(x => x.Code)
            .NotEmpty()
            .WithMessage("Department code is required.")
            .MaximumLength(20)
            .WithMessage("Department code cannot exceed 20 characters.");

        RuleFor(x => x.Code)
            .Matches("^[A-Za-z0-9]+$")
            .WithMessage("Department code must contain only letters and numbers.");
    }
}