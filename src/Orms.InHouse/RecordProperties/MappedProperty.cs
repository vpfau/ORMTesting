using System.Reflection;

namespace Orms.InHouse.RecordProperties;

// What the factory knows about one public settable property of T. Built once per T.
internal abstract class MappedProperty
{
    private static readonly NullabilityInfoContext Nullability = new();

    public PropertyInfo Info { get; }
    public string Name => Info.Name;
    public Type PropertyType => Info.PropertyType;

    // true if the declared type accepts null: `string?`, `int?`. `string` and `int` do not.
    public bool AllowsNull { get; }

    protected MappedProperty(PropertyInfo info)
    {
        Info = info;
        AllowsNull = Nullability.Create(info).WriteState != NullabilityState.NotNull;
    }
}
