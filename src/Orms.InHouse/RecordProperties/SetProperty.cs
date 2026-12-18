using System.Linq.Expressions;
using System.Reflection;

namespace Orms.InHouse.RecordProperties;

// Regular `{ get; set; }`: set after construction through a compiled setter.
internal sealed class SetProperty<T> : MappedProperty
{
    public Action<T, object?> Setter { get; }

    public SetProperty(PropertyInfo info) : base(info) =>
        Setter = MakeSetter(info);

    // (T instance, object? value) => instance.Property = (PropertyType)value
    private static Action<T, object?> MakeSetter(PropertyInfo info)
    {
        var instance = Expression.Parameter(typeof(T), "instance");
        var value = Expression.Parameter(typeof(object), "value");
        var assign = Expression.Assign(
            Expression.Property(instance, info),
            Expression.Convert(value, info.PropertyType));

        return Expression.Lambda<Action<T, object?>>(assign, instance, value).Compile();
    }
}
