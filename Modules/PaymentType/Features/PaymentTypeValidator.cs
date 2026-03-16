using cartint_api.Models.Entities;
using cartint_api.Models.Interfaces.Core.Services;
using cartint_api.Modules.PaymentType.DTO;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace cartint_api.Modules.PaymentType.Features
{
    public class PaymentTypeValidator : AbstractValidator<PaymentTypeDTO>
    {
        private readonly IUnitOfWork _unitOfWork;

        public PaymentTypeValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            RuleFor(x => x.guid)
                .NotNull()
                .WithMessage("PaymentType guid property is required.");

            RuleFor(x => x.type)
                .NotEmpty()
                .WithMessage("PaymentType Type property is required.")
                .MaximumLength(255)
                .WithMessage("PaymentType Type must not exceed 255 characters.");

            RuleSet("Create", () =>
            {
                RuleFor(x => x.guid)
                    .MustAsync(async (entity, value, cancellationToken) =>
                    {
                        return !await _unitOfWork.Repository<payment_type>()
                            .GetQueryable(cancellationToken)
                            .AnyAsync(x => x.guid == value, cancellationToken);
                    })
                    .WithMessage("PaymentType with this GUID already exists.");
            });

            RuleSet("Update", () =>
            {
                RuleFor(x => x.guid)
                    .NotNull()
                    .WithMessage("PaymentType GUID is required for update.");
            });
        }
    }
}
