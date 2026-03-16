using cartint_api.Models.Entities;
using cartint_api.Models.Interfaces.Core.Services;
using cartint_api.Modules.ItemType.DTO;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace cartint_api.Modules.ItemType.Features
{
    public class ItemTypeValidator : AbstractValidator<ItemTypeDTO>
    {
        private readonly IUnitOfWork _unitOfWork;

        public ItemTypeValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            RuleFor(x => x.guid)
                .NotNull()
                .WithMessage("ItemType guid property is required.");

            RuleFor(x => x.type)
                .NotEmpty()
                .WithMessage("ItemType Type property is required.")
                .MaximumLength(255)
                .WithMessage("ItemType Type must not exceed 255 characters.");

            RuleSet("Create", () =>
            {
                RuleFor(x => x.guid)
                    .MustAsync(async (entity, value, cancellationToken) =>
                    {
                        return !await _unitOfWork.Repository<item_type>()
                            .GetQueryable(cancellationToken)
                            .AnyAsync(x => x.guid == value, cancellationToken);
                    })
                    .WithMessage("ItemType with this GUID already exists.");
            });

            RuleSet("Update", () =>
            {
                RuleFor(x => x.guid)
                    .NotNull()
                    .WithMessage("ItemType GUID is required for update.");
            });
        }
    }
}
