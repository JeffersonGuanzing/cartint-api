using cartint_api.Models.Entities;
using cartint_api.Models.Interfaces.Core.Services;
using cartint_api.Modules.BookingServices.DTO;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace cartint_api.Modules.Features
{
    public class BookingServicesValidator : AbstractValidator<BookingServicesDTO>
    {
        private readonly IUnitOfWork _unitOfWork;

        public BookingServicesValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            RuleFor(x => x.guid)
                .NotNull()
                .WithMessage("BookingServices guid property is required.");

            RuleFor(x => x.booking_id)
                .NotNull()
                .MustAsync(async (entity, value, cancellationToken) =>
                {
                    return !await _unitOfWork.Repository<bookings>()
                        .GetQueryable(cancellationToken)
                        .AnyAsync(x => x.guid == value, cancellationToken);
                })
                .WithMessage("BookingServices Booking ID property is required.");

            RuleFor(x => x.service_id)
                .NotNull()
                .MustAsync(async (entity, value, cancellationToken) =>
                    {
                        return !await _unitOfWork.Repository<services>()
                            .GetQueryable(cancellationToken)
                            .AnyAsync(x => x.guid == value, cancellationToken);
                    })
                .WithMessage("BookingServices Service ID property is required.");

            RuleFor(x => x.vehicle_type_id)
              .NotNull()
              .MustAsync(async (entity, value, cancellationToken) =>
                    {
                        return !await _unitOfWork.Repository<vehicle_types>()
                            .GetQueryable(cancellationToken)
                            .AnyAsync(x => x.guid == value, cancellationToken);
                    })
              .WithMessage("BookingServices Vehicle Type ID property is required.");

            RuleFor(x => x.quantity)
              .NotNull()
              .WithMessage("BookingServices Quantity property is required.");

            RuleFor(x => x.unit_price)
              .NotNull()
              .WithMessage("BookingServices Unit Price property is required.");

            RuleFor(x => x.subtotal)
              .NotNull()
              .WithMessage("BookingServices Subtotal property is required.");

            RuleSet("Create", () =>
            {
                RuleFor(x => x.guid)
                    .MustAsync(async (entity, value, cancellationToken) =>
                    {
                        return !await _unitOfWork.Repository<booking_services>()
                            .GetQueryable(cancellationToken)
                            .AnyAsync(x => x.guid == value, cancellationToken);
                    })
                    .WithMessage("BookingServices with this GUID already exists.");
            });

            RuleSet("Update", () =>
            {
                RuleFor(x => x.guid)
                    .NotNull()
                    .WithMessage("BookingServices GUID is required for update.");
            });
        }
    }
}
