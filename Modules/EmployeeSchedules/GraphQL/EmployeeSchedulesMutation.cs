using cartint_api.Models.Classes.Responses.Core;
using cartint_api.Models.Entities;
using cartint_api.Modules.EmployeeSchedules.DTO;
using cartint_api.Modules.EmployeeSchedules.Features;
using cartint_api.Services.Builders;
using HotChocolate.Types;

namespace cartint_api.Modules.GraphQL.Mutations
{
    public partial class Mutation
    {
        public async Task<Response<employee_schedules>> CreateEmployeeSchedulesAsync(
            EmployeeSchedulesDTO input,
            [Service] EmployeeSchedulesService _service,
            [Service] ResponseBuilder<employee_schedules> _builder,
            [Service] EmployeeSchedulesValidator _validator,
            CancellationToken cancellationToken
            )
        {
            var result = await _validator.ValidateAsync(input, cancellationToken);
            if (!result.IsValid)
                return _builder.HandleValidationError(result);
            return await _service.CreateAsync(input, cancellationToken);
        }

        public async Task<Response<employee_schedules>> UpdateEmployeeSchedulesAsync(
            EmployeeSchedulesDTO input,
            [Service] EmployeeSchedulesService _service,
            [Service] ResponseBuilder<employee_schedules> _builder,
            [Service] EmployeeSchedulesValidator _validator,
            CancellationToken cancellationToken
            )
        {
            var result = await _validator.ValidateAsync(input, cancellationToken);
            if (!result.IsValid)
                return _builder.HandleValidationError(result);
            return await _service.UpdateAsync(input, cancellationToken);
        }

        public async Task<Response<employee_schedules>> DeleteEmployeeSchedulesAsync(
            Guid guid,
            [Service] EmployeeSchedulesService _service,
            CancellationToken cancellationToken
            )
        {
            return await _service.DeleteAsync(guid, cancellationToken);
        }
    }
}
