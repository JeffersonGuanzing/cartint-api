using cartint_api.Models.Entities;
using cartint_api.Models.Interfaces.Core.Services;
using cartint_api.Modules.Booking.DTO;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace cartint_api.Modules.Booking.Features
{
    public class BookingValidator : AbstractValidator<BookingDTO>
    {
        private readonly IUnitOfWork _unitOfWork;

        public BookingValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            RuleFor(x => x.guid)
                .NotNull()
                .WithMessage("Booking guid property is required.");

            //RuleFor(x => x.customer_id)
            //    .NotNull()
            //    .MustAsync(async (entity, value, cancellationToken) =>
            //    {
            //        return !await _unitOfWork.Repository<customers>()
            //            .GetQueryable(cancellationToken)
            //            .AnyAsync(x => x.guid == value, cancellationToken);
            //    })
            //    .WithMessage("Booking Customer ID is required.");

            //RuleFor(x => x.employee_id)
            //    .NotNull()
            //    .MustAsync(async (entity, value, cancellationToken) =>
            //    {
            //        return !await _unitOfWork.Repository<employees>()
            //            .GetQueryable(cancellationToken)
            //            .AnyAsync(x => x.guid == value, cancellationToken);
            //    })
            //    .WithMessage("Booking Employee ID is required.");

            RuleFor(x => x.service_date)
                .NotNull()
                .WithMessage("Booking Service Date is required.");

            RuleFor(x => x.service_time)
                .NotNull()
                .WithMessage("Booking Service Time is required.");

            //RuleFor(x => x.service_location)
            //     .NotEmpty()
            //     .WithMessage("Booking Service Location is required.");

            //RuleFor(x => x.latitude)
            //    .NotEmpty()
            //    .WithMessage("Booking Latitude is required.");

            //RuleFor(x => x.longitude)
            //    .NotEmpty()
            //    .WithMessage("Booking Longitude is required.");

            RuleFor(x => x.total_amount)
                .NotEmpty()
                .WithMessage("Booking Total Amount is required.");

            //RuleFor(x => x.deposit_amount)
            //    .NotEmpty()
            //    .WithMessage("Booking Deposit Amount is required.");

            //RuleFor(x => x.payment_status_id)
            //    .NotNull()
            //    .WithMessage("Booking Deposit Amount is required.");

            RuleSet("Create", () =>
            {
                RuleFor(x => x.guid)
                    .MustAsync(async (entity, value, cancellationToken) =>
                    {
                        return !await _unitOfWork.Repository<bookings>()
                            .GetQueryable(cancellationToken)
                            .AnyAsync(x => x.guid == value, cancellationToken);
                    })
                    .WithMessage("Booking with this GUID already exists.");
            });

            RuleSet("Update", () =>
            {
                RuleFor(x => x.guid)
                    .NotNull()
                    .WithMessage("Booking GUID is required for update.");
            });
        }
    }
}
