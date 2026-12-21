using System.Data.Common;
using System.Linq.Expressions;
using Orms.InHouse.RecordProperties;

namespace Orms.InHouse;

// Compiles (instance, reader, ordinals) => { if (ordinals[0] >= 0) instance.Prop1 = <read column>; ... }
// An ordinal of -1 means the result set has no such column, so the property is skipped.
internal static class SetterCompiler<T> where T : class
{
    public static Action<T, DbDataReader, int[]> Compile(SetProperty[] setProperties)
    {
        var instance = Expression.Parameter(typeof(T), "instance");
        var reader = Expression.Parameter(typeof(DbDataReader), "reader");
        var ordinals = Expression.Parameter(typeof(int[]), "ordinals");

        var assignments = setProperties.Select((property, i) =>
        {
            var ordinal = Expression.ArrayIndex(ordinals, Expression.Constant(i));
            return (Expression)Expression.IfThen(
                Expression.GreaterThanOrEqual(ordinal, Expression.Constant(0)),
                Expression.Assign(
                    Expression.Property(instance, property.Info),
                    ColumnReader.Read(reader, ordinal, property, typeof(T).Name)));
        }).ToList();

        Expression body = assignments.Count == 0 ? Expression.Empty() : Expression.Block(assignments);

        return Expression.Lambda<Action<T, DbDataReader, int[]>>(body, instance, reader, ordinals).Compile();
    }
}
