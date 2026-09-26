using AutoMapper;
using cartint_api.Models.Classes.Responses.Core;
using cartint_api.Models.Entities;
using cartint_api.Models.Interfaces.Core.Services;
using cartint_api.Modules.Vehicle.DTO;
using cartint_api.Services.Auxillary.Builders;
using cartint_api.Services.Builders;
using cartint_api.Services.Intermediary.Keycloack;
using HotChocolate.Types;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using System.Net;

namespace cartint_api.Modules.Vehicle.Features
{
    public class VehicleService(
        IUnitOfWork _unitOfWork,
        ResponseBuilder<vehicles> _responseBuilder,
        IClockService _clockService,
        IMapper _mapper,
        KeycloakTokenReader _keycloakTokenReader,
        IHttpContextAccessor _accessor
        ) : BaseService<vehicles>(_unitOfWork, _responseBuilder, _clockService, _mapper, _keycloakTokenReader, _accessor)
    {
        public async Task<Response<vehicles>> CreateAsync(VehicleDTO input, CancellationToken cancellationToken = default)
        {
            try
            {
                var isAdmin = _keycloakTokenReader.IsAdmin();
                var userId = _keycloakTokenReader.GetUserId();

                // Enforce customer ownership: non-admin customers can only create vehicles for themselves
                if (!isAdmin)
                {
                    if (!Guid.TryParse(userId, out var callerCustomerId) || callerCustomerId == Guid.Empty)
                    {
                        return _responseBuilder.BuildErrorResponse(HttpStatusCode.Forbidden, "Forbidden.", "Unable to identify customer account.", null);
                    }
                    // Override any client-supplied customer_id to prevent spoofing
                    input = input with { customer_id = callerCustomerId };
                }

                var data = _mapper.Map<vehicles>(input);
                data.created_at = _clockService.Now;
                await _repository.AddAsync(data, cancellationToken);
                await _unitOfWork.CommitAsync(cancellationToken);
                return _responseBuilder.BuildSuccessResponse(HttpStatusCode.Created, "Vehicle Created.", "Vehicle has been successfully created.", data);
            }
            catch (Exception ex)
            {
                return _responseBuilder.BuildErrorResponse(HttpStatusCode.InternalServerError, "Internal Server Error", ex.Message, ex.StackTrace ?? "No Stack Trace", "VehicleService", null);
            }
        }

        public async Task<Response<vehicles>> UpdateAsync(VehicleDTO input, CancellationToken cancellationToken)
        {
            try
            {
                var data = await _repository.GetQueryable(cancellationToken).FirstOrDefaultAsync(x => x.guid == input.guid);
                if (data is null)
                {
                    return _responseBuilder.BuildErrorResponse(HttpStatusCode.NotFound, "Not Found.", "Vehicle with GUID " + input.guid + " does not exist.", null);
                }

                var isAdmin = _keycloakTokenReader.IsAdmin();
                if (!isAdmin)
                {
                    if (!Guid.TryParse(_keycloakTokenReader.GetUserId(), out var callerCustomerId) || data.customer_id != callerCustomerId)
                    {
                        return _responseBuilder.BuildErrorResponse(HttpStatusCode.Forbidden, "Forbidden.", "You are not allowed to modify this vehicle.", null);
                    }
                    // Prevent ownership hijacking
                    var originalCustomerId = data.customer_id;
                    _mapper.Map(input, data);
                    data.customer_id = originalCustomerId;
                    await _unitOfWork.SaveChangesAsync(cancellationToken);
                    return _responseBuilder.BuildSuccessResponse(HttpStatusCode.OK, "Vehicle Updated.", "Vehicle has been successfully updated.", data);
                }

                _mapper.Map(input, data);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
                return _responseBuilder.BuildSuccessResponse(HttpStatusCode.OK, "Vehicle Updated.", "Vehicle has been successfully updated.", data);
            }
            catch (Exception ex)
            {
                return _responseBuilder.BuildErrorResponse(HttpStatusCode.InternalServerError, "Internal Server Error", ex.Message, ex.StackTrace ?? "No Stack Trace", "Service", null);
            }
        }

        public async Task<Response<vehicles>> DeleteAsync(Guid guid, CancellationToken cancellationToken)
        {
            try
            {
                var data = await _repository.GetQueryable(cancellationToken).FirstOrDefaultAsync(x => x.guid == guid);
                if (data is null)
                {
                    return _responseBuilder.BuildErrorResponse(HttpStatusCode.NotFound, "Not Found.", "Vehicle with GUID " + guid + " does not exist.", null);
                }

                var isAdmin = _keycloakTokenReader.IsAdmin();
                if (!isAdmin)
                {
                    if (!Guid.TryParse(_keycloakTokenReader.GetUserId(), out var callerCustomerId) || data.customer_id != callerCustomerId)
                    {
                        return _responseBuilder.BuildErrorResponse(HttpStatusCode.Forbidden, "Forbidden.", "You are not allowed to delete this vehicle.", null);
                    }
                }

                _repository.Delete(data);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
                return _responseBuilder.BuildSuccessResponse(HttpStatusCode.OK, "Vehicle Deleted.", "Vehicle has been successfully deleted.", data);
            }
            catch (Exception ex)
            {
                return _responseBuilder.BuildErrorResponse(HttpStatusCode.InternalServerError, "Internal Server Error", ex.Message, ex.StackTrace ?? "No Stack Trace", "Service", null);
            }
        }

        public IQueryable<vehicles> GetQueryable(CancellationToken cancellationToken)
        {
            var query = _repository.GetQueryable(cancellationToken).AsNoTracking();
            var isAdmin = _keycloakTokenReader.IsAdmin();
            if (!isAdmin)
            {
                var userId = _keycloakTokenReader.GetUserId();
                if (Guid.TryParse(userId, out var customerId) && customerId != Guid.Empty)
                {
                    query = query.Where(v => v.customer_id == customerId);
                }
                else
                {
                    query = query.Where(v => false);
                }
            }
            return query;
        }
    }
}
