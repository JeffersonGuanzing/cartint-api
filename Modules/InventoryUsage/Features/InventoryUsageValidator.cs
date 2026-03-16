using cartint_api.Models.Entities;
using cartint_api.Models.Interfaces.Core.Services;
using cartint_api.Modules.InventoryUsage.DTO;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace cartint_api.Modules.InventoryUsage.Features
{
    public class InventoryUsageValidator : AbstractValidator<InventoryUsageDTO>
    {
        private readonly IUnitOfWork _unitOfWork;

        public InventoryUsageValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            RuleFor(x => x.guid)
                .NotNull()
                .WithMessage("InventoryUsage guid property is required.");

            RuleFor(x => x.booking_id)
                .NotNull()
                .WithMessage("InventoryUsage Booking ID property is required.");

            RuleFor(x => x.inventory_id)
                .NotNull()
                .WithMessage("InventoryUsage Inventory ID property is required.");

            RuleFor(x => x.quantity_used)
                .NotNull()
                .WithMessage("InventoryUsage Quantity Used property is required.");

            RuleFor(x => x.usage_date)
                .NotNull()
                .WithMessage("InventoryUsage Usage Date property is required.");

            RuleSet("Create", () =>
            {
                RuleFor(x => x.guid)
                    .MustAsync(async (entity, value, cancellationToken) =>
                    {
                        return !await _unitOfWork.Repository<inventory_usage>()
                            .GetQueryable(cancellationToken)
                            .AnyAsync(x => x.guid == value, cancellationToken);
                    })
                    .WithMessage("InventoryUsage with this GUID already exists.");
            });

            RuleSet("Update", () =>
            {
                RuleFor(x => x.guid)
                    .NotNull()
                    .WithMessage("InventoryUsage GUID is required for update.");
            });
        }
    }
}
