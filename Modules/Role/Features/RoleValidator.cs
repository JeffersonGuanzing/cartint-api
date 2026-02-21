using cartint_api.Models.Entities;
using cartint_api.Models.Interfaces.Core.Services;
using cartint_api.Modules.Role.DTO;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace cartint_api.Modules.Role.Features
{
    public class RoleValidator : AbstractValidator<RoleDTO>
    {
        private readonly IUnitOfWork _unitOfWork;

        public RoleValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            RuleFor(x => x.guid)
                .NotNull()
                .WithMessage("Role guid property is required.");

            RuleFor(x => x.description)
                .NotEmpty()
                .WithMessage("Role Description property is required.");

            RuleSet("Create", () =>
            {
                RuleFor(x => x.guid)
                    .MustAsync(async (entity, value, cancellationToken) =>
                    {
                        return !await _unitOfWork.Repository<role>()
                            .GetQueryable(cancellationToken)
                            .AsNoTracking()
                            .AnyAsync(x => x.guid == value);
                    })
                    .WithMessage("Bin Type guid must be unique.");
            });
        }
    }
}
