using AutoMapper;
using cartint_api.Models.Classes.Helpers.DTO;
using cartint_api.Models.Interfaces.Core.Repositories;
using cartint_api.Services.Auxillary.Builders;
using cartint_api.Services.Auxillary.Helpers;
using cartint_api.Services.Intermediary.Keycloack;
using System.Linq.Expressions;

namespace cartint_api.Models.Interfaces.Core.Services;

public abstract class BaseService<T>(
    IClockService clockService,
    IHttpContextAccessor accessor,
    IConfiguration configuration,
    ResponseBuilder<T> responseBuilder,
    EmailService emailService,
    KeycloakTokenReader keycloakTokenReader,
    IRepository<T> repository,
    IMapper mapper,
    IUnitOfWork unitOfWork
    ) where T : class
{
    protected readonly IClockService _clockService = clockService;
    protected readonly IConfiguration _configuration = configuration;
    protected readonly IHttpContextAccessor _accessor = accessor;
    protected readonly ResponseBuilder<T> _response = responseBuilder;
    protected readonly EmailService _emailService = emailService;
    protected readonly KeycloakTokenReader _keycloakTokenReader = keycloakTokenReader;
    protected readonly IRepository<T> _repository = repository;
    protected readonly IMapper _mapper = mapper;
    protected readonly IUnitOfWork _unitOfWork = unitOfWork;

    public async Task<BaseDTO> InitializeBaseToken()
    {
        var decodedToken = await Task.Run(() => _keycloakTokenReader.DecodeToken());
        return new BaseDTO
        {
            baseToken = new BaseToken
            {
                user = decodedToken?.Payload["sub"] != null
                    ? Guid.Parse(decodedToken?.Payload["sub"].ToString())
                    : Guid.Empty,
                ip = _accessor?.HttpContext?.Connection?.RemoteIpAddress?.ToString() ?? "Unknown IP"
            }
        };
    }

    // Expose the CRUD-level methods for the benefit of GraphQL layer and internal service operations
    public abstract Task<IQueryable<T>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    public abstract Task<IQueryable<T>> GetAllAsync(CancellationToken cancellationToken = default);
    public abstract Task<T> AddSingleAsync(T entity, CancellationToken cancellationToken = default);
    public abstract Task<IEnumerable<T>> AddMultipleAsync(IEnumerable<T> entities, CancellationToken cancellationToken = default);
    public abstract Task<T> UpdateSingleAsync(T entity, CancellationToken cancellationToken = default);
    public abstract Task<IEnumerable<T>> UpdateMultipleAsync(IEnumerable<T> entities, CancellationToken cancellationToken = default);
    public abstract Task<T> DeactivateSingleAsync(Guid id, CancellationToken cancellationToken = default);
    public abstract Task<IQueryable<T>> QueryAsync(IEnumerable<Expression<Func<T, object>>>? includes = null, CancellationToken cancellationToken = default);
}