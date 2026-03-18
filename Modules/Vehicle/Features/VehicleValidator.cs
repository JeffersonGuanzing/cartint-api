using cartint_api.Models.Entities;
using cartint_api.Models.Interfaces.Core.Services;
using cartint_api.Modules.Vehicle.DTO;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace cartint_api.Modules.Vehicle.Features
{
    public class VehicleValidator : AbstractValidator<VehicleDTO>
    {
        private readonly IUnitOfWork _unitOfWork;

        public VehicleValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            RuleFor(x => x.guid)
                .NotNull()
                .WithMessage("Vehicle guid property is required.");

            RuleFor(x => x.customer_id)
                .NotNull()
                .WithMessage("Vehicle Customer ID property is required.");

            RuleFor(x => x.vehicle_type_id)
                .NotNull()
                .WithMessage("Vehicle Vehicle Type ID property is required.");

            RuleFor(x => x.make)
                .NotEmpty()
                .WithMessage("Vehicle Make property is required.")
                .MaximumLength(255)
                .WithMessage("Vehicle Make must not exceed 255 characters.");

            RuleFor(x => x.model)
               .NotEmpty()
               .WithMessage("Vehicle Model property is required.")
               .MaximumLength(255)
               .WithMessage("Vehicle Model must not exceed 255 characters.");

            RuleFor(x => x.year)
                .NotNull()
                .WithMessage("Vehicle Year property is required.");

            RuleFor(x => x.color)
                .NotNull()
                .WithMessage("Vehicle Color property is required.");

            RuleFor(x => x.license_plate)
                .NotNull()
                .WithMessage("Vehicle License Plate is required.");

            RuleSet("Create", () =>
            {
                RuleFor(x => x.guid)
                    .MustAsync(async (entity, value, cancellationToken) =>
                    {
                        return !await _unitOfWork.Repository<vehicles>()
                            .GetQueryable(cancellationToken)
                            .AnyAsync(x => x.guid == value, cancellationToken);
                    })
                    .WithMessage("Vehicle with this GUID already exists.");
            });

            RuleSet("Update", () =>
            {
                RuleFor(x => x.guid)
                    .NotNull()
                    .WithMessage("Vehicle GUID is required for update.");
            });
        }
    }
}
