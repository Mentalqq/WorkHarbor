using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace WorkHarbor.SharedKernel.Persistence;

public static class BaseEntityModelBuilderExtensions
{
    // Owned types and derived types are skipped: the filter and the row version belong to the root entity's table.
    public static ModelBuilder ApplyBaseEntityConventions(this ModelBuilder modelBuilder)
    {
        var roots = modelBuilder.Model.GetEntityTypes()
            .Where(type => type.BaseType is null && !type.IsOwned() && typeof(BaseEntity).IsAssignableFrom(type.ClrType))
            .ToList();

        foreach (var root in roots)
        {
            modelBuilder.Entity(root.ClrType).Property(nameof(BaseEntity.RowVersion)).IsRowVersion().IsRequired();
            root.SetQueryFilter(NotDeleted(root.ClrType));
        }

        return modelBuilder;
    }

    private static LambdaExpression NotDeleted(Type entityType)
    {
        var entity = Expression.Parameter(entityType, "e");
        var deletedAt = Expression.Property(entity, nameof(BaseEntity.DeletedAt));

        return Expression.Lambda(Expression.Equal(deletedAt, Expression.Constant(null, typeof(DateTime?))), entity);
    }
}
