using AutoMapper;
using cartint_api.Models.Classes.Responses.Core;
using cartint_api.Models.Entities;
using cartint_api.Models.Interfaces.Core.Services;
using cartint_api.Modules.EmployeeSchedules.DTO;
using cartint_api.Services.Auxillary.Builders;
using cartint_api.Services.Builders;
using cartint_api.Services.Intermediary.Keycloack;
using HotChocolate.Types;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using System.Net;

namespace cartint_api.Modules.EmployeeSchedules.Features
{
    public class EmployeeSchedulesService(
        IUnitOfWork _unitOfWork,
        ResponseBuilder<employee_schedules> _responseBuilder,
        IClockService _clockService,
        IMapper _mapper,
        KeycloakTokenReader _keycloakTokenReader,
        IHttpContextAccessor _accessor
        ) : BaseService<employee_schedules>(_unitOfWork, _responseBuilder, _clockService, _mapper, _keycloakTokenReader, _accessor)
    {
        public async Task<Response<employee_schedules>> CreateAsync(EmployeeSchedulesDTO input, CancellationToken cancellationToken = default)
        {
            try
            {
                var data = _mapper.Map<employee_schedules>(input);
                data.created_at = _clockService.Now;
                await _repository.AddAsync(data, cancellationToken);
                await _unitOfWork.CommitAsync(cancellationToken);
                return _responseBuilder.BuildSuccessResponse(HttpStatusCode.Created, "EmployeeSchedules Created.", "EmployeeSchedules has been successfully created.", data);
            }
            catch (Exception ex)
            {
                return _responseBuilder.BuildErrorResponse(HttpStatusCode.InternalServerError, "Internal Server Error", ex.Message, ex.StackTrace ?? "No Stack Trace", "EmployeeSchedulesService", null);
            }
        }

        public async Task<Response<employee_schedules>> UpdateAsync(EmployeeSchedulesDTO input, CancellationToken cancellationToken)
        {
            try
            {
                var data = await _repository.GetQueryable(cancellationToken).FirstOrDefaultAsync(x => x.guid == input.guid);
                if (data is null)
                {
                    return _responseBuilder.BuildErrorResponse(HttpStatusCode.NotFound, "Not Found.", "EmployeeSchedules with GUID " + input.guid + " does not exist.", null);
                }
                _mapper.Map(input, data);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
                return _responseBuilder.BuildSuccessResponse(HttpStatusCode.OK, "EmployeeSchedules Updated.", "EmployeeSchedules has been successfully updated.", data);
            }
            catch (Exception ex)
            {
                return _responseBuilder.BuildErrorResponse(HttpStatusCode.InternalServerError, "Internal Server Error", ex.Message, ex.StackTrace ?? "No Stack Trace", "Service", null);
            }
        }

        public async Task<Response<employee_schedules>> DeleteAsync(Guid guid, CancellationToken cancellationToken)
        {
            try
            {
                var data = await _repository.GetQueryable(cancellationToken).FirstOrDefaultAsync(x => x.guid == guid);
                if (data is null)
                {
                    return _responseBuilder.BuildErrorResponse(HttpStatusCode.NotFound, "Not Found.", "EmployeeSchedules with GUID " + guid + " does not exist.", null);
                }
                _repository.Delete(data);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
                return _responseBuilder.BuildSuccessResponse(HttpStatusCode.OK, "EmployeeSchedules Deleted.", "EmployeeSchedules has been successfully deleted.", data);
            }
            catch (Exception ex)
            {
                return _responseBuilder.BuildErrorResponse(HttpStatusCode.InternalServerError, "Internal Server Error", ex.Message, ex.StackTrace ?? "No Stack Trace", "Service", null);
            }
        }

        public IQueryable<employee_schedules> GetQueryable(CancellationToken cancellationToken)
        {
            return _repository.GetQueryable(cancellationToken).AsNoTracking();
        }
    }
}
