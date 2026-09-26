using AutoMapper;
using cartint_api.Models.Classes.Responses.Core;
using cartint_api.Models.Entities;
using cartint_api.Models.Interfaces.Core.Services;
using cartint_api.Modules.Customers.DTO;
using cartint_api.Services.Builders;
using cartint_api.Services.Intermediary.Keycloack;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace cartint_api.Modules.Customers.Features
{
    public class CustomersService(
        IUnitOfWork _unitOfWork,
        ResponseBuilder<customers> _responseBuilder,
        IClockService _clockService,
        IMapper _mapper,
        KeycloakTokenReader _keycloakTokenReader,
        IHttpContextAccessor _accessor,
        KeyCloakFactoryService _keycloakFactoryService,
        IConfiguration _configuration
        ) : BaseService<customers>(_unitOfWork, _responseBuilder, _clockService, _mapper, _keycloakTokenReader, _accessor)
    {
        private readonly IConfiguration _Configuration = _configuration;
        private readonly KeyCloakFactoryService _keyCloakFactoryService = _keycloakFactoryService;
        public async Task<Response<customers>> CreateAsync(CustomersDTO input, CancellationToken cancellationToken = default)
        {
            try
            {
                var data = _mapper.Map<customers>(input);
                data.created_at = _clockService.Now;

                var temporaryPassword = _Configuration["KeyCloak-UserDefaultPassword"];
                if (temporaryPassword is null)
                {
                    return _responseBuilder.BuildErrorResponse(
                        HttpStatusCode.Conflict,
                        "The configuration 'KeyCloak-UserDefaultPassword' is missing.",
                        "The configuration 'KeyCloak-UserDefaultPassword' is missing.",
                        data);
                }

                var existingUser = await _keyCloakFactoryService.GetUser(input.email!);
                if (existingUser is not null)
                {
                    return _responseBuilder.BuildErrorResponse(
                        HttpStatusCode.Conflict,
                        "Customer Email Already Exists.",
                        "Customer email already exists",
                        data);
                }

                var userId = await _keyCloakFactoryService.CreateUserAsync(
                      input.email!,
                      input.first_name!,
                      input.last_name!,
                      input.email!,
                      true,
                      null,
                      null,
                      temporaryPassword
                  );

                data.guid = Guid.Parse(userId);

                await _repository.AddAsync(data, cancellationToken);
                await _unitOfWork.CommitAsync(cancellationToken);
                return _responseBuilder.BuildSuccessResponse(
                    HttpStatusCode.Created,
                    "Customers Created.",
                    "Customers has been successfully created.",
                    data);
            }
            catch (Exception ex)
            {
                return _responseBuilder.BuildErrorResponse(HttpStatusCode.InternalServerError, "Internal Server Error", ex.Message, null, "CustomersService", null);
            }
        }

        public async Task<Response<customers>> UpdateAsync(CustomersDTO input, CancellationToken cancellationToken)
        {
            try
            {
                var data = await _repository.GetQueryable(cancellationToken).FirstOrDefaultAsync(x => x.guid == input.guid);
                if (data is null)
                {
                    return _responseBuilder.BuildErrorResponse(HttpStatusCode.NotFound, "Not Found.", "Customers with GUID " + input.guid + " does not exist.", null);
                }
                _mapper.Map(input, data);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
                return _responseBuilder.BuildSuccessResponse(HttpStatusCode.OK, "Customers Updated.", "Customers has been successfully updated.", data);
            }
            catch (Exception ex)
            {
                return _responseBuilder.BuildErrorResponse(HttpStatusCode.InternalServerError, "Internal Server Error", ex.Message, ex.StackTrace ?? "No Stack Trace", "Service", null);
            }
        }

        public async Task<Response<customers>> DeleteAsync(Guid guid, CancellationToken cancellationToken)
        {
            try
            {
                var data = await _repository.GetQueryable(cancellationToken).FirstOrDefaultAsync(x => x.guid == guid);
                if (data is null)
                {
                    return _responseBuilder.BuildErrorResponse(HttpStatusCode.NotFound, "Not Found.", "Customers with GUID " + guid + " does not exist.", null);
                }
                _repository.Delete(data);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
                return _responseBuilder.BuildSuccessResponse(HttpStatusCode.OK, "Customers Deleted.", "Customers has been successfully deleted.", data);
            }
            catch (Exception ex)
            {
                return _responseBuilder.BuildErrorResponse(HttpStatusCode.InternalServerError, "Internal Server Error", ex.Message, ex.StackTrace ?? "No Stack Trace", "Service", null);
            }
        }

        public IQueryable<customers> GetQueryable(CancellationToken cancellationToken)
        {
            return _repository.GetQueryable(cancellationToken).AsNoTracking();
        }
    }
}
