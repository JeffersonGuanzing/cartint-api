using cartint_api.Models.Entities;
using cartint_api.Models.Interfaces.Core.Services;
using cartint_api.Modules.ServiceType.DTO;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace cartint_api.Modules.ServiceType.Features
{
    public class ServiceTypeValidator : AbstractValidator<ServiceTypeDTO>
    {
        private readonly IUnitOfWork _unitOfWork;

        public ServiceTypeValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            RuleFor(x => x.guid)
                .NotNull()
                .WithMessage("ServiceType guid property is required.");

            RuleFor(x => x.name)
                .NotEmpty()
                .WithMessage("ServiceType Name property is required.")
                .MaximumLength(255)
                .WithMessage("ServiceType Name must not exceed 255 characters.");

            RuleSet("Create", () =>
            {
                RuleFor(x => x.guid)
                    .MustAsync(async (entity, value, cancellationToken) =>
                    {
                        return !await _unitOfWork.Repository<service_type>()
                            .GetQueryable(cancellationToken)
                            .AnyAsync(x => x.guid == value, cancellationToken);
                    })
                    .WithMessage("ServiceType with this GUID already exists.");
            });

            RuleSet("Update", () =>
            {
                RuleFor(x => x.guid)
                    .NotNull()
                    .WithMessage("ServiceType GUID is required for update.");
            });
        }
    }
}
