using System.Linq.Expressions;
using System.Reflection;

namespace cartint_api.Services.Auxillary.Builders;

public class SpecificationBuilder<T> where T : class
{
    public List<Expression<Func<T, object>>> BuildIncludes(params string[] propertyNames)
    {
        var includes = new List<Expression<Func<T, object>>>();

        foreach (var propertyName in propertyNames)
        {
            var parameter = Expression.Parameter(typeof(T), "x");
            var property = typeof(T).GetProperty(propertyName, BindingFlags.Public | BindingFlags.Instance);

            if (property == null)
                throw new ArgumentException($"Property '{propertyName}' does not exist on type '{typeof(T).Name}'.");

            var propertyAccess = Expression.Property(parameter, property);
            var lambda = Expression.Lambda<Func<T, object>>(propertyAccess, parameter);
            includes.Add(lambda);
        }

        return includes;
    }
}