using cartint_api.Models.Entities;
using cartint_api.Models.Interfaces.Core.Services;
using cartint_api.Modules.Reviews.DTO;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace cartint_api.Modules.Reviews.Features
{
    public class ReviewsValidator : AbstractValidator<ReviewsDTO>
    {
        private readonly IUnitOfWork _unitOfWork;

        public ReviewsValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            RuleFor(x => x.guid)
                .NotNull()
                .WithMessage("Reviews guid property is required.");

            RuleFor(x => x.booking_id)
                .NotNull()
                .WithMessage("Reviews Booking ID is required.");

            RuleFor(x => x.customer_id)
              .NotNull()
              .WithMessage("Reviews Customer ID property is required.");

            RuleFor(x => x.rating)
              .NotNull()
              .WithMessage("Reviews Rating property is required.");

            RuleFor(x => x.comment)
              .NotEmpty()
              .WithMessage("Reviews Commment property is required.")
              .MaximumLength(255)
              .WithMessage("Reviews Commment must not exceed 255 characters.");

            RuleSet("Create", () =>
            {
                RuleFor(x => x.guid)
                    .MustAsync(async (entity, value, cancellationToken) =>
                    {
                        return !await _unitOfWork.Repository<reviews>()
                            .GetQueryable(cancellationToken)
                            .AnyAsync(x => x.guid == value, cancellationToken);
                    })
                    .WithMessage("Reviews with this GUID already exists.");
            });

            RuleSet("Update", () =>
            {
                RuleFor(x => x.guid)
                    .NotNull()
                    .WithMessage("Reviews GUID is required for update.");
            });
        }
    }
}
