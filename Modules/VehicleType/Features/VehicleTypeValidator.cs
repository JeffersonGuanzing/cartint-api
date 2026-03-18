using cartint_api.Models.Entities;
using cartint_api.Models.Interfaces.Core.Services;
using cartint_api.Modules.VehicleType.DTO;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace cartint_api.Modules.VehicleType.Features
{
    public class VehicleTypeValidator : AbstractValidator<VehicleTypeDTO>
    {
        private readonly IUnitOfWork _unitOfWork;

        public VehicleTypeValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            RuleFor(x => x.guid)
                .NotNull()
                .WithMessage("VehicleType guid property is required.");

            RuleFor(x => x.type_name)
                .NotEmpty()
                .WithMessage("VehicleType Type Name property is required.")
                .MaximumLength(255)
                .WithMessage("VehicleType Type Name must not exceed 255 characters.");

            RuleFor(x => x.price_multiplier)
                .NotNull()
                .WithMessage("VehicleType Price Multiplayer is required.");

            RuleSet("Create", () =>
            {
                RuleFor(x => x.guid)
                    .MustAsync(async (entity, value, cancellationToken) =>
                    {
                        return !await _unitOfWork.Repository<vehicle_types>()
                            .GetQueryable(cancellationToken)
                            .AnyAsync(x => x.guid == value, cancellationToken);
                    })
                    .WithMessage("VehicleType with this GUID already exists.");
            });

            RuleSet("Update", () =>
            {
                RuleFor(x => x.guid)
                    .NotNull()
                    .WithMessage("VehicleType GUID is required for update.");
            });
        }
    }
}
