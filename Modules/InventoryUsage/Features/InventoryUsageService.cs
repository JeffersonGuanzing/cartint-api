using AutoMapper;
using cartint_api.Models.Classes.Responses.Core;
using cartint_api.Models.Entities;
using cartint_api.Models.Interfaces.Core.Services;
using cartint_api.Modules.InventoryUsage.DTO;
using cartint_api.Services.Auxillary.Builders;
using cartint_api.Services.Builders;
using cartint_api.Services.Intermediary.Keycloack;
using HotChocolate.Types;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using System.Net;

namespace cartint_api.Modules.InventoryUsage.Features
{
    public class InventoryUsageService(
        IUnitOfWork _unitOfWork,
        ResponseBuilder<inventory_usage> _responseBuilder,
        IClockService _clockService,
        IMapper _mapper,
        KeycloakTokenReader _keycloakTokenReader,
        IHttpContextAccessor _accessor
        ) : BaseService<inventory_usage>(_unitOfWork, _responseBuilder, _clockService, _mapper, _keycloakTokenReader, _accessor)
    {
        public async Task<Response<inventory_usage>> CreateAsync(InventoryUsageDTO input, CancellationToken cancellationToken = default)
        {
            try
            {
                var data = _mapper.Map<inventory_usage>(input);
                await _repository.AddAsync(data, cancellationToken);
                await _unitOfWork.CommitAsync(cancellationToken);
                return _responseBuilder.BuildSuccessResponse(HttpStatusCode.Created, "InventoryUsage Created.", "InventoryUsage has been successfully created.", data);
            }
            catch (Exception ex)
            {
                return _responseBuilder.BuildErrorResponse(HttpStatusCode.InternalServerError, "Internal Server Error", ex.Message, ex.StackTrace ?? "No Stack Trace", "InventoryUsageService", null);
            }
        }

        public async Task<Response<inventory_usage>> UpdateAsync(InventoryUsageDTO input, CancellationToken cancellationToken)
        {
            try
            {
                var data = await _repository.GetQueryable(cancellationToken).FirstOrDefaultAsync(x => x.guid == input.guid);
                if (data is null)
                {
                    return _responseBuilder.BuildErrorResponse(HttpStatusCode.NotFound, "Not Found.", "InventoryUsage with GUID " + input.guid + " does not exist.", null);
                }
                _mapper.Map(input, data);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
                return _responseBuilder.BuildSuccessResponse(HttpStatusCode.OK, "InventoryUsage Updated.", "InventoryUsage has been successfully updated.", data);
            }
            catch (Exception ex)
            {
                return _responseBuilder.BuildErrorResponse(HttpStatusCode.InternalServerError, "Internal Server Error", ex.Message, ex.StackTrace ?? "No Stack Trace", "Service", null);
            }
        }

        public async Task<Response<inventory_usage>> DeleteAsync(Guid guid, CancellationToken cancellationToken)
        {
            try
            {
                var data = await _repository.GetQueryable(cancellationToken).FirstOrDefaultAsync(x => x.guid == guid);
                if (data is null)
                {
                    return _responseBuilder.BuildErrorResponse(HttpStatusCode.NotFound, "Not Found.", "InventoryUsage with GUID " + guid + " does not exist.", null);
                }
                _repository.Delete(data);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
                return _responseBuilder.BuildSuccessResponse(HttpStatusCode.OK, "InventoryUsage Deleted.", "InventoryUsage has been successfully deleted.", data);
            }
            catch (Exception ex)
            {
                return _responseBuilder.BuildErrorResponse(HttpStatusCode.InternalServerError, "Internal Server Error", ex.Message, ex.StackTrace ?? "No Stack Trace", "Service", null);
            }
        }

        public IQueryable<inventory_usage> GetQueryable(CancellationToken cancellationToken)
        {
            return _repository.GetQueryable(cancellationToken).AsNoTracking();
        }
    }
}
