using cartint_api.Models.Entities;
using cartint_api.Models.Interfaces.Core.Services;
using cartint_api.Modules.Customers.DTO;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace cartint_api.Modules.Customers.Features
{
    public class CustomersValidator : AbstractValidator<CustomersDTO>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CustomersValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            RuleFor(x => x.guid)
                .NotNull()
                .WithMessage("Customers guid property is required.");

            RuleFor(x => x.first_name)
                .NotEmpty()
                .WithMessage("Customers First Name property is required.")
                .MaximumLength(255)
                .WithMessage("Customers First Name must not exceed 255 characters.");

            RuleFor(x => x.last_name)
                .NotEmpty()
                .WithMessage("Customers Last Name property is required.")
                .MaximumLength(255)
                .WithMessage("Customers Last Name must not exceed 255 characters.");

            RuleFor(x => x.email)
                .NotEmpty()
                .WithMessage("Customers Email Name property is required.")
                .MaximumLength(255)
                .WithMessage("Customers Email Name must not exceed 255 characters.");

            RuleFor(x => x.phone)
                .NotEmpty()
                .WithMessage("Customers Phone property is required.")
                .MaximumLength(255)
                .WithMessage("Customers Phone must not exceed 255 characters.");

            //RuleFor(x => x.address)
            //   .NotEmpty()
            //   .WithMessage("Customers Address property is required.")
            //   .MaximumLength(255)
            //   .WithMessage("Customers Address must not exceed 255 characters.");

            //RuleFor(x => x.city)
            //  .NotEmpty()
            //  .WithMessage("Customers City property is required.")
            //  .MaximumLength(255)
            //  .WithMessage("Customers City must not exceed 255 characters.");

            //RuleFor(x => x.postal_code)
            //  .NotEmpty()
            //  .WithMessage("Customers Postal Code is required.")
            //  .MaximumLength(255)
            //  .WithMessage("Customers Postal Code must not exceed 255 characters.");

            RuleSet("Create", () =>
            {
                RuleFor(x => x.guid)
                    .MustAsync(async (entity, value, cancellationToken) =>
                    {
                        return !await _unitOfWork.Repository<customers>()
                            .GetQueryable(cancellationToken)
                            .AnyAsync(x => x.guid == value, cancellationToken);
                    })
                    .WithMessage("Customers with this GUID already exists.");
            });

            RuleSet("Update", () =>
            {
                RuleFor(x => x.guid)
                    .NotNull()
                    .WithMessage("Customers GUID is required for update.");
            });
        }
    }
}
