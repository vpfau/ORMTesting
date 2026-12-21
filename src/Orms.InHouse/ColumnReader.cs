using System.Data.Common;
using System.Linq.Expressions;
using System.Reflection;
using Orms.InHouse.RecordProperties;

namespace Orms.InHouse;

// Builds the expression that reads one column into a property value without boxing:
//   reader.IsDBNull(ordinal) ? (null | throw) : (PropertyType)reader.GetFieldValue<ColumnType>(ordinal)
// GetFieldValue<T> does not box only for the exact column types (int, decimal, DateTime, ...).
// Enums and Nullable<T> would box, so we read the plain type and convert it here.
internal static class ColumnReader
{
    private static readonly MethodInfo IsDbNullMethod =
        typeof(DbDataReader).GetMethod(nameof(DbDataReader.IsDBNull), [typeof(int)])!;

    private static readonly MethodInfo GetFieldValueMethod =
        typeof(DbDataReader).GetMethod(nameof(DbDataReader.GetFieldValue))!;

    private static readonly MethodInfo NullNotAllowedMethod =
        typeof(ColumnReader).GetMethod(nameof(NullNotAllowed), BindingFlags.NonPublic | BindingFlags.Static)!;

    public static Expression Read(Expression reader, Expression ordinal, MappedProperty property, string entity)
    {
        var type = property.PropertyType;
        var underlying = Nullable.GetUnderlyingType(type) ?? type;                              // int? -> int
        var columnType = underlying.IsEnum ? Enum.GetUnderlyingType(underlying) : underlying;   // enum -> int

        Expression value = Expression.Call(reader, GetFieldValueMethod.MakeGenericMethod(columnType), ordinal);
        if (underlying != columnType)
            value = Expression.Convert(value, underlying);
        if (type != underlying)
            value = Expression.Convert(value, type);

        Expression onNull = property.AllowsNull
            ? Expression.Default(type)
            : Expression.Throw(
                Expression.Call(NullNotAllowedMethod, Expression.Constant(entity), Expression.Constant(property.Name)),
                type);

        return Expression.Condition(Expression.Call(reader, IsDbNullMethod, ordinal), onNull, value);
    }

    private static InvalidOperationException NullNotAllowed(string entity, string property) =>
        new($"{entity}.{property}: the column is NULL but the property does not accept null.");
}
