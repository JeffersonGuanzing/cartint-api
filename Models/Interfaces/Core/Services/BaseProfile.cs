using AutoMapper;
using AutoMapper.Internal;

namespace cartint_api.Models.Interfaces.Core.Services;

public abstract class BaseProfile : Profile
{
    protected BaseProfile()
    {
        // Common mapping configurations
        ApplyNullHandlingConfiguration();
    }

    // Common configuration for handling nulls that all profiles can use
    protected void ApplyNullHandlingConfiguration()
    {
        this.Internal().ForAllMaps((map, expression) =>
            expression.ForAllMembers(opts => opts.Condition(
                (src, dest, srcValue) => srcValue != null
            ))
        );
    }
}