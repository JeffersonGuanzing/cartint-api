using AutoMapper;
using cartint_api.Models.Classes.Responses.Core;
using cartint_api.Models.Entities;
using cartint_api.Models.Interfaces.Core.Services;
using cartint_api.Modules.Role.DTO;
using cartint_api.Services.Auxillary.Builders;
using cartint_api.Services.Builders;
using cartint_api.Services.Intermediary.Keycloack;
using HotChocolate.Types;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using NPOI.SS.Formula.Functions;
using System.Linq.Expressions;
using System.Net;

namespace cartint_api.Modules.Role.Features
{
    public class RoleService(
        IUnitOfWork _unitOfWork,
        ResponseBuilder<role> _responseBuilder,
        IClockService _clockService,
        IMapper _mapper,
        KeycloakTokenReader _keycloakTokenReader,
        IHttpContextAccessor _accessor,
        IMemoryCache _cache
        ) : BaseService<role>(_unitOfWork, _responseBuilder, _clockService, _mapper, _keycloakTokenReader, _accessor)
    {
        private const string ROLE_CACHE_KEY = "Roles_All";

        public async Task<Response<role>> CreateAsync(RoleDTO input, CancellationToken cancellationToken = default)
        {
            try
            {
                var data = _mapper.Map<role>(input);
                data.created_at = _clockService.Now;
                
                await _repository.AddAsync(data, cancellationToken);
                await _unitOfWork.CommitAsync(cancellationToken);

                _cache.Remove(ROLE_CACHE_KEY);

                return _responseBuilder.BuildSuccessResponse(HttpStatusCode.Created, "Role Created.", "Role has been successfully created.", data);
            }
            catch (Exception ex)
            {
                return _responseBuilder.BuildErrorResponse(HttpStatusCode.InternalServerError, "Internal Server Error", ex.Message, ex.StackTrace ?? "No Stack Trace", "RoleService", null);
            }
        }

        public async Task<Response<role>> UpdateAsync(RoleDTO input, CancellationToken cancellationToken)
        {
            try
            {
                var data = await _repository
                      .GetQueryable(cancellationToken)
                      .FirstOrDefaultAsync(x => x.guid == input.guid);
                if (data is null)
                {
                    return _responseBuilder.BuildErrorResponse(HttpStatusCode.NotFound, "Not Found.", $"Role with GUID {input.guid} does not exist.", null);
                }
                _mapper.Map(input, data);

                await _unitOfWork.SaveChangesAsync(cancellationToken);

                _cache.Remove(ROLE_CACHE_KEY);

                return _responseBuilder.BuildSuccessResponse(HttpStatusCode.OK, "Role Updated.", "Role has been successfully updated.", data);
            }
            catch (Exception ex)
            {
                return _responseBuilder.BuildErrorResponse(HttpStatusCode.InternalServerError, "Internal Server Error", ex.Message, ex.StackTrace ?? "No Stack Trace", "Service", null);
            }
        }

        public async Task<Response<role>> DeleteAsync(Guid guid, CancellationToken cancellationToken)
        {
            try
            {
                var data = await _repository
                  .GetQueryable(cancellationToken)
                  .FirstOrDefaultAsync(x => x.guid == guid);
                if (data is null)
                {
                    return _responseBuilder.BuildErrorResponse(HttpStatusCode.NotFound, "Not Found.", $"Role with GUID {guid} does not exist.", null);
                }

                _repository.Delete(data);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                _cache.Remove(ROLE_CACHE_KEY);

                return _responseBuilder.BuildSuccessResponse(HttpStatusCode.OK, "Role Deleted.", "Role has been successfully deleted.", data);
            }
            catch (Exception ex)
            {
                return _responseBuilder.BuildErrorResponse(HttpStatusCode.InternalServerError, "Internal Server Error", ex.Message, ex.StackTrace ?? "No Stack Trace", "Service", null);
            }
        }

        public IQueryable<role> GetQueryable(CancellationToken cancellationToken)
        {
            return _repository.GetQueryable(cancellationToken).AsNoTracking();
        }

        public async Task<List<role>> GetCachedRolesAsync(CancellationToken cancellationToken)
        {
            if (!_cache.TryGetValue(ROLE_CACHE_KEY, out List<role> roles))
            {
                roles = await _repository.GetQueryable(cancellationToken)
                    .AsNoTracking()
                    .ToListAsync(cancellationToken);

                var cacheEntryOptions = new MemoryCacheEntryOptions()
                    .SetSlidingExpiration(TimeSpan.FromMinutes(30))
                    .SetAbsoluteExpiration(TimeSpan.FromHours(1));

                _cache.Set(ROLE_CACHE_KEY, roles, cacheEntryOptions);
            }

            return roles;
        }
    }
}
