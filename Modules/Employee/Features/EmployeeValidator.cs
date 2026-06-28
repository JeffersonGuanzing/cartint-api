using cartint_api.Models.Entities;
using cartint_api.Models.Interfaces.Core.Services;
using cartint_api.Modules.Employee.DTO;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace cartint_api.Modules.Employee.Features
{
    public class EmployeeValidator : AbstractValidator<EmployeeDTO>
    {
        private readonly IUnitOfWork _unitOfWork;

        public EmployeeValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            RuleFor(x => x.guid)
                .NotNull()
                .WithMessage("Employee guid property is required.");

            RuleFor(x => x.first_name)
                .NotEmpty()
                .WithMessage("Employee First Name property is required.")
                .MaximumLength(255)
                .WithMessage("Employee First Name must not exceed 255 characters.");

            RuleFor(x => x.last_name)
                .NotEmpty()
                .WithMessage("Employee Last Name property is required.")
                .MaximumLength(255)
                .WithMessage("Employee Last Name must not exceed 255 characters.");

            RuleFor(x => x.email)
                .NotEmpty()
                .WithMessage("Employee Email property is required.")
                .MaximumLength(255)
                .WithMessage("Employee Email must not exceed 255 characters.");

            RuleFor(x => x.phone)
                .NotEmpty()
                .WithMessage("Employee Phone property is required.")
                .MaximumLength(255)
                .WithMessage("Employee Phone must not exceed 255 characters.");

            RuleFor(x => x.hire_date)
                .NotNull()
                .WithMessage("Employee Hire Data is required.");

            RuleFor(x => x.role_id)
                .NotNull()
                .WithMessage("Employee Role ID is required.");

            RuleFor(x => x.hourly_rate)
               .NotNull()
               .WithMessage("Employee Hourly Rate property is required.");

            RuleSet("Create", () =>
            {
                RuleFor(x => x.guid)
                    .MustAsync(async (entity, value, cancellationToken) =>
                    {
                        return !await _unitOfWork.Repository<employees>()
                            .GetQueryable(cancellationToken)
                            .AnyAsync(x => x.guid == value, cancellationToken);
                    })
                    .WithMessage("Employee with this GUID already exists.");

                RuleFor(x => x.email)
                   .MustAsync(async (entity, value, cancellationToken) =>
                   {
                       return !await _unitOfWork.Repository<employees>()
                           .GetQueryable(cancellationToken)
                           .AnyAsync(x => x.email == value, cancellationToken);
                   })
                   .WithMessage("Employee with this email already exists.");
            });

            RuleSet("Update", () =>
            {
                RuleFor(x => x.guid)
                    .NotNull()
                    .WithMessage("Employee GUID is required for update.");
            });
        }
    }
}
