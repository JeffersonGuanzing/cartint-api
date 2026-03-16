using cartint_api.Models.Entities;
using cartint_api.Models.Interfaces.Core.Services;
using cartint_api.Modules.Payments.DTO;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace cartint_api.Modules.Payments.Features
{
    public class PaymentsValidator : AbstractValidator<PaymentsDTO>
    {
        private readonly IUnitOfWork _unitOfWork;

        public PaymentsValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            RuleFor(x => x.guid)
                .NotNull()
                .WithMessage("Payments guid property is required.");

            RuleFor(x => x.booking_id)
                .NotNull()
                .WithMessage("Payments Booking ID property is required.");

            RuleFor(x => x.amount)
               .NotNull()
               .WithMessage("Payments Amount property is required.");

            RuleFor(x => x.payment_method_id)
               .NotNull()
               .WithMessage("Payments Method ID is required.");

            RuleFor(x => x.payment_type_id)
                .NotNull()
                .WithMessage("Payments Type ID is required.");

            RuleFor(x => x.transaction_reference)
                .NotEmpty()
                .WithMessage("Payments Transaction Reference is required.")
                .MaximumLength(255)
                .WithMessage("Payments Transaction Reference must not exceed 255 characters.");

            RuleFor(x => x.notes)
                .NotEmpty()
                .WithMessage("Payments Notes is required.")
                .MaximumLength(255)
                .WithMessage("Payments Notes must not exceed 255 characters.");

            RuleSet("Create", () =>
            {
                RuleFor(x => x.guid)
                    .MustAsync(async (entity, value, cancellationToken) =>
                    {
                        return !await _unitOfWork.Repository<payments>()
                            .GetQueryable(cancellationToken)
                            .AnyAsync(x => x.guid == value, cancellationToken);
                    })
                    .WithMessage("Payments with this GUID already exists.");
            });

            RuleSet("Update", () =>
            {
                RuleFor(x => x.guid)
                    .NotNull()
                    .WithMessage("Payments GUID is required for update.");
            });
        }
    }
}
