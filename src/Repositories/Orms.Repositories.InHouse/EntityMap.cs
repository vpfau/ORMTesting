using System.Reflection;

namespace Orms.Repositories.InHouse;

// What the in-house ORM knows about the table of T. Built once per T.
public static class EntityMap<T> where T : class
{
    // Convention: Customer -> dbo.Customers
    public static readonly string Table = $"dbo.{typeof(T).Name}s";

    // Public settable properties of simple types. Collections (Customer.Orders, Order.Items) are not columns.
    public static readonly string[] Columns = typeof(T)
        .GetProperties(BindingFlags.Instance | BindingFlags.Public)
        .Where(p => p.SetMethod is { IsPublic: true } && IsSimple(p.PropertyType))
        .Select(p => p.Name)
        .ToArray();

    public static readonly string SelectAll =
        $"SELECT {string.Join(", ", Columns)} FROM {Table} ORDER BY Id";

    public static readonly string SelectById =
        $"SELECT {string.Join(", ", Columns)} FROM {Table} WHERE Id = @id";

    private static bool IsSimple(Type type)
    {
        type = Nullable.GetUnderlyingType(type) ?? type;
        return type.IsPrimitive || type.IsEnum
            || type == typeof(string) || type == typeof(decimal) || type == typeof(DateTime)
            || type == typeof(Guid) || type == typeof(DateTimeOffset) || type == typeof(byte[]);
    }
}
