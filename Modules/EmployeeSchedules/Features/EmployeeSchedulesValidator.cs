using cartint_api.Models.Entities;
using cartint_api.Models.Interfaces.Core.Services;
using cartint_api.Modules.EmployeeSchedules.DTO;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace cartint_api.Modules.EmployeeSchedules.Features
{
    public class EmployeeSchedulesValidator : AbstractValidator<EmployeeSchedulesDTO>
    {
        private readonly IUnitOfWork _unitOfWork;

        public EmployeeSchedulesValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            RuleFor(x => x.guid)
                .NotNull()
                .WithMessage("EmployeeSchedules guid property is required.");

            RuleFor(x => x.employee_id)
                .NotNull()
                .WithMessage("EmployeeSchedules Employee ID property is required.");

            RuleFor(x => x.start_time)
                .NotNull()
                .WithMessage("EmployeeSchedules Start Time property is required.");

            RuleFor(x => x.end_time)
                .NotNull()
                .WithMessage("EmployeeSchedules End Time property is required.");

            RuleFor(x => x.notes)
               .NotNull()
               .WithMessage("EmployeeSchedules Notes property is required.");

            RuleFor(x => x.is_available)
               .NotNull()
               .WithMessage("EmployeeSchedules Is Available property is required.");

            RuleSet("Create", () =>
            {
                RuleFor(x => x.guid)
                    .MustAsync(async (entity, value, cancellationToken) =>
                    {
                        return !await _unitOfWork.Repository<employee_schedules>()
                            .GetQueryable(cancellationToken)
                            .AnyAsync(x => x.guid == value, cancellationToken);
                    })
                    .WithMessage("EmployeeSchedules with this GUID already exists.");
            });

            RuleSet("Update", () =>
            {
                RuleFor(x => x.guid)
                    .NotNull()
                    .WithMessage("EmployeeSchedules GUID is required for update.");
            });
        }
    }
}
