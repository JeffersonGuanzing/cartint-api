using cartint_api.Models.Entities;
using cartint_api.Models.Interfaces.Core.Services;
using cartint_api.Modules.Inventory.DTO;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace cartint_api.Modules.Inventory.Features
{
    public class InventoryValidator : AbstractValidator<InventoryDTO>
    {
        private readonly IUnitOfWork _unitOfWork;

        public InventoryValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            RuleFor(x => x.guid)
                .NotNull()
                .WithMessage("Inventory guid property is required.");

            RuleFor(x => x.item_name)
                .NotEmpty()
                .WithMessage("Inventory Name property is required.")
                .MaximumLength(255)
                .WithMessage("Inventory Name must not exceed 255 characters.");

            RuleFor(x => x.item_type_id)
                .NotNull()
                .WithMessage("Inventory Item Type Id property is required.");

            RuleFor(x => x.quantity_in_stock)
                .NotNull()
                .WithMessage("Inventory In Stock is required.");

            RuleFor(x => x.unit_of_measure)
                .NotNull()
                .WithMessage("Inventory Unit of Measure is required.");

            RuleFor(x => x.reorder_level)
                .NotNull()
                .WithMessage("Inventory Reroder Level is required.");

            RuleFor(x => x.unit_cost)
                .NotNull()
                .WithMessage("Inventory Unit Cost is required.");

            RuleFor(x => x.supplier)
                .NotEmpty()
                .WithMessage("Inventory Supplier is required.");

            RuleFor(x => x.last_restocked)
                .NotNull()
                .WithMessage("Inventory Last Restocked is required.");

            RuleSet("Create", () =>
            {
                RuleFor(x => x.guid)
                    .MustAsync(async (entity, value, cancellationToken) =>
                    {
                        return !await _unitOfWork.Repository<inventory>()
                            .GetQueryable(cancellationToken)
                            .AnyAsync(x => x.guid == value, cancellationToken);
                    })
                    .WithMessage("Inventory with this GUID already exists.");
            });

            RuleSet("Update", () =>
            {
                RuleFor(x => x.guid)
                    .NotNull()
                    .WithMessage("Inventory GUID is required for update.");
            });
        }
    }
}
