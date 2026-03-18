using cartint_api.Models.Entities;
using cartint_api.Models.Interfaces.Core.Services;
using cartint_api.Modules.Services.DTO;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace cartint_api.Modules.Services.Features
{
    public class ServicesValidator : AbstractValidator<ServicesDTO>
    {
        private readonly IUnitOfWork _unitOfWork;

        public ServicesValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            RuleFor(x => x.guid)
                .NotNull()
                .WithMessage("Services guid property is required.");

            RuleFor(x => x.category_id)
                .NotNull()
                .WithMessage("Services Category ID property is required.");

            RuleFor(x => x.name)
                .NotEmpty()
                .WithMessage("Services Name property is required.")
                .MaximumLength(255)
                .WithMessage("Services Name must not exceed 255 characters.");

            RuleFor(x => x.description)
                .NotEmpty()
                .WithMessage("Services Description property is required.")
                .MaximumLength(255)
                .WithMessage("Services Description must not exceed 255 characters.");

            RuleFor(x => x.service_type_id)
                .NotNull()
                .WithMessage("Services Service Type ID property is required.");

            RuleFor(x => x.base_price)
                .NotNull()
                .WithMessage("Services Base Price property is required.");

            RuleFor(x => x.estimated_duration)
                .NotNull()
                .WithMessage("Services Estimated Duration property is required.");

            RuleSet("Create", () =>
            {
                RuleFor(x => x.guid)
                    .MustAsync(async (entity, value, cancellationToken) =>
                    {
                        return !await _unitOfWork.Repository<services>()
                            .GetQueryable(cancellationToken)
                            .AnyAsync(x => x.guid == value, cancellationToken);
                    })
                    .WithMessage("Services with this GUID already exists.");
            });

            RuleSet("Update", () =>
            {
                RuleFor(x => x.guid)
                    .NotNull()
                    .WithMessage("Services GUID is required for update.");
            });
        }
    }
}
