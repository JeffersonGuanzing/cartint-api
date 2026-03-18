using cartint_api.Models.Entities;
using cartint_api.Models.Interfaces.Core.Services;
using cartint_api.Modules.ServiceCategories.DTO;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace cartint_api.Modules.ServiceCategories.Features
{
    public class ServiceCategoriesValidator : AbstractValidator<ServiceCategoriesDTO>
    {
        private readonly IUnitOfWork _unitOfWork;

        public ServiceCategoriesValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            RuleFor(x => x.guid)
                .NotNull()
                .WithMessage("ServiceCategories guid property is required.");

            RuleFor(x => x.name)
                .NotEmpty()
                .WithMessage("ServiceCategories Name property is required.")
                .MaximumLength(255)
                .WithMessage("ServiceCategories Name must not exceed 255 characters.");

            RuleSet("Create", () =>
            {
                RuleFor(x => x.guid)
                    .MustAsync(async (entity, value, cancellationToken) =>
                    {
                        return !await _unitOfWork.Repository<service_categories>()
                            .GetQueryable(cancellationToken)
                            .AnyAsync(x => x.guid == value, cancellationToken);
                    })
                    .WithMessage("ServiceCategories with this GUID already exists.");
            });

            RuleSet("Update", () =>
            {
                RuleFor(x => x.guid)
                    .NotNull()
                    .WithMessage("ServiceCategories GUID is required for update.");
            });
        }
    }
}
