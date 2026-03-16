using cartint_api.Models.Entities;
using cartint_api.Models.Interfaces.Core.Services;
using cartint_api.Modules.PaymentMethod.DTO;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace cartint_api.Modules.PaymentMethod.Features
{
    public class PaymentMethodValidator : AbstractValidator<PaymentMethodDTO>
    {
        private readonly IUnitOfWork _unitOfWork;

        public PaymentMethodValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            RuleFor(x => x.guid)
                .NotNull()
                .WithMessage("PaymentMethod guid property is required.");

            RuleFor(x => x.method)
                .NotEmpty()
                .WithMessage("PaymentMethod Method property is required.")
                .MaximumLength(255)
                .WithMessage("PaymentMethod Method must not exceed 255 characters.");

            RuleSet("Create", () =>
            {
                RuleFor(x => x.guid)
                    .MustAsync(async (entity, value, cancellationToken) =>
                    {
                        return !await _unitOfWork.Repository<payment_method>()
                            .GetQueryable(cancellationToken)
                            .AnyAsync(x => x.guid == value, cancellationToken);
                    })
                    .WithMessage("PaymentMethod with this GUID already exists.");
            });

            RuleSet("Update", () =>
            {
                RuleFor(x => x.guid)
                    .NotNull()
                    .WithMessage("PaymentMethod GUID is required for update.");
            });
        }
    }
}
