

using System.Linq.Expressions;

namespace Resume.Domain.Common.Specifications;

public interface ISpecification<T>
{
    Expression<Func<T, bool>> ToExpression();

    bool IsSatisfiedBy(T entity)
        => ToExpression().Compile()(entity);
}
