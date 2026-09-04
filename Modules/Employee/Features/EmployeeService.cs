using AutoMapper;
using cartint_api.Models.Classes.Responses.Core;
using cartint_api.Models.Entities;
using cartint_api.Models.Interfaces.Core.Services;
using cartint_api.Modules.Employee.DTO;
using cartint_api.Services.Builders;
using cartint_api.Services.Intermediary.Keycloack;
using cartint_api.Services.Intermediary.KeyCloak;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace cartint_api.Modules.Employee.Features
{
    public class EmployeeService(
        IUnitOfWork _unitOfWork,
        ResponseBuilder<employees> _responseBuilder,
        IClockService _clockService,
        IMapper _mapper,
        KeycloakTokenReader _keycloakTokenReader,
        IHttpContextAccessor _accessor,
        KeyCloakFactoryService _keycloakFactoryService
        ) : BaseService<employees>(_unitOfWork, _responseBuilder, _clockService, _mapper, _keycloakTokenReader, _accessor)
    {
        private readonly KeyCloakFactoryService _keyCloakFactoryService = _keycloakFactoryService;
        public async Task<Response<employees>> CreateAsync(EmployeeDTO input, CancellationToken cancellationToken = default)
        {
            try
            {
                var data = _mapper.Map<employees>(input);
                data.created_at = _clockService.Now;

                var existingUser = await _keyCloakFactoryService.GetUser(input.email!);

                if (existingUser is not null)
                {
                    return _responseBuilder.BuildErrorResponse
                        (HttpStatusCode.Conflict,
                        "Employee Email Already Exists.",
                        "Employee email already exists",
                        data);
                }

                var userId = await _keyCloakFactoryService.CreateUserAsync(
                        input.email!,
                        input.first_name!,
                        input.last_name!,
                        input.email!,
                        true,
                        null,
                        null
                    );

                data.guid = Guid.Parse(userId);

                await _repository.AddAsync(data, cancellationToken);
                await _unitOfWork.CommitAsync(cancellationToken);
                return _responseBuilder.BuildSuccessResponse(HttpStatusCode.Created, "Employee Created.", "Employee has been successfully created.", data);
            }
            catch (Exception ex)
            {
                return _responseBuilder.BuildErrorResponse(HttpStatusCode.InternalServerError, "Internal Server Error", ex.Message, null, "EmployeeService", null);
            }
        }

        public async Task<Response<employees>> UpdateAsync(EmployeeDTO input, CancellationToken cancellationToken)
        {
            try
            {
                var data = await _repository.GetQueryable(cancellationToken).FirstOrDefaultAsync(x => x.guid == input.guid);
                if (data is null)
                {
                    return _responseBuilder.BuildErrorResponse(HttpStatusCode.NotFound, "Not Found.", "Employee with GUID " + input.guid + " does not exist.", null);
                }
                _mapper.Map(input, data);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
                return _responseBuilder.BuildSuccessResponse(HttpStatusCode.OK, "Employee Updated.", "Employee has been successfully updated.", data);
            }
            catch (Exception ex)
            {
                return _responseBuilder.BuildErrorResponse(HttpStatusCode.InternalServerError, "Internal Server Error", ex.Message, ex.StackTrace ?? "No Stack Trace", "Service", null);
            }
        }

        public async Task<Response<employees>> DeleteAsync(Guid guid, CancellationToken cancellationToken)
        {
            try
            {
                var data = await _repository.GetQueryable(cancellationToken).FirstOrDefaultAsync(x => x.guid == guid);
                if (data is null)
                {
                    return _responseBuilder.BuildErrorResponse(HttpStatusCode.NotFound, "Not Found.", "Employee with GUID " + guid + " does not exist.", null);
                }
                _repository.Delete(data);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
                return _responseBuilder.BuildSuccessResponse(HttpStatusCode.OK, "Employee Deleted.", "Employee has been successfully deleted.", data);
            }
            catch (Exception ex)
            {
                return _responseBuilder.BuildErrorResponse(HttpStatusCode.InternalServerError, "Internal Server Error", ex.Message, ex.StackTrace ?? "No Stack Trace", "Service", null);
            }
        }

        public IQueryable<employees> GetQueryable(CancellationToken cancellationToken)
        {
            return _repository.GetQueryable(cancellationToken).AsNoTracking();
        }
    }
}
