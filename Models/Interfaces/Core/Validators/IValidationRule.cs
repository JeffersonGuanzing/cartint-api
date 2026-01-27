using cartint_api.Models.Classes.Enums;

namespace cartint_api.Models.Interfaces.Core.Validators;

public interface IValidationRule<in T>
{
    Task<(bool isValid, List<string> errors)> Validate(T entity);
    bool IsApplicableFor(ValidationType validationType);
}