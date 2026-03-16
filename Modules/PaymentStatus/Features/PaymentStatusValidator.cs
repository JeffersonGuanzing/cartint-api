using cartint_api.Models.Entities;
using cartint_api.Models.Interfaces.Core.Services;
using cartint_api.Modules.PaymentStatus.DTO;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace cartint_api.Modules.PaymentStatus.Features
{
    public class PaymentStatusValidator : AbstractValidator<PaymentStatusDTO>
    {
        private readonly IUnitOfWork _unitOfWork;

        public PaymentStatusValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            RuleFor(x => x.guid)
                .NotNull()
                .WithMessage("PaymentStatus guid property is required.");

            RuleFor(x => x.status)
                .NotEmpty()
                .WithMessage("PaymentStatus Status property is required.")
                .MaximumLength(255)
                .WithMessage("PaymentStatus Status must not exceed 255 characters.");

            RuleSet("Create", () =>
            {
                RuleFor(x => x.guid)
                    .MustAsync(async (entity, value, cancellationToken) =>
                    {
                        return !await _unitOfWork.Repository<payment_status>()
                            .GetQueryable(cancellationToken)
                            .AnyAsync(x => x.guid == value, cancellationToken);
                    })
                    .WithMessage("PaymentStatus with this GUID already exists.");
            });

            RuleSet("Update", () =>
            {
                RuleFor(x => x.guid)
                    .NotNull()
                    .WithMessage("PaymentStatus GUID is required for update.");
            });
        }
    }
}
