using AutoMapper;
using cartint_api.Models.Classes.Helpers.DTO;
using cartint_api.Models.Interfaces.Core.Repositories;
using cartint_api.Services.Auxillary.Builders;
using cartint_api.Services.Auxillary.Helpers;
using cartint_api.Services.Builders;
using cartint_api.Services.Intermediary.Keycloack;
using System.Linq.Expressions;

namespace cartint_api.Models.Interfaces.Core.Services;

public abstract class BaseService<T>(
    IUnitOfWork unitOfWork,
    ResponseBuilder<T> responseBuilder,
    IClockService clockService,
    IMapper mapper,
    KeycloakTokenReader keycloakTokenReader,
    IHttpContextAccessor accessor
    ) where T : class
{   
    protected readonly IClockService _clockService = clockService;
    protected readonly IHttpContextAccessor _accessor = accessor;
    protected readonly ResponseBuilder<T> _responseBuilder = responseBuilder;
    protected readonly KeycloakTokenReader _keycloakTokenReader = keycloakTokenReader;
    protected readonly IMapper _mapper = mapper;
    protected readonly IUnitOfWork _unitOfWork = unitOfWork;

    protected IRepository<T> _repository => _unitOfWork.Repository<T>();
    private BaseToken? _cachedBaseToken;
    protected BaseToken _baseToken => _cachedBaseToken ??= InitializeBaseToken();
    private BaseToken InitializeBaseToken()
    {
        var decodedToken = _keycloakTokenReader.DecodeToken();
        return new BaseToken
        {
            user = decodedToken?.Payload["sub"] != null
                ? Guid.Parse(decodedToken?.Payload["sub"].ToString()!)
                : Guid.Empty,
            ip = _accessor?.HttpContext?.Connection?.RemoteIpAddress?.ToString() ?? "Unknown IP"
        };
    }
}