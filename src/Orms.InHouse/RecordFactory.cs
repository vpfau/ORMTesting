using System.Data;
using System.Reflection;
using System.Runtime.CompilerServices;
using Orms.InHouse.RecordProperties;

namespace Orms.InHouse;

// Creates T from an IDataRecord. Everything that depends only on T is built once, in the static constructor.
public static class RecordFactory<T> where T : class
{
    // ReSharper disable once StaticMemberInGenericType
    internal static readonly InitProperty[] InitProperties;
    internal static readonly SetProperty<T>[] SetProperties;

    // (record, ordinals) => new T { InitProp1 = Read(...), InitProp2 = Read(...) }
    private static readonly Func<IDataRecord, int[], T> Initializer;

    static RecordFactory()
    {
        var properties = typeof(T)
            .GetProperties(BindingFlags.Instance | BindingFlags.Public)
            .Where(p => p.SetMethod is { IsPublic: true })
            .ToArray();

        InitProperties = properties.Where(IsInitOnly).Select(p => new InitProperty(p)).ToArray();
        SetProperties = properties.Where(p => !IsInitOnly(p)).Select(p => new SetProperty<T>(p)).ToArray();
        Initializer = InitializerCompiler<T>.Compile(InitProperties);
    }

    // Single row: the index is built inside. Many rows: build the index once and pass it.
    public static T Create(IDataRecord record, ColumnIndex<T>? index = null)
    {
        index ??= ColumnIndex<T>.For(record);

        var instance = Initializer(record, index.InitOrdinals);

        foreach (var (ordinal, property) in index.Setters)
        {
            if (record.IsDBNull(ordinal))
            {
                if (!property.AllowsNull)
                    throw NullNotAllowed(property.Name);

                property.Setter(instance, null);
                continue;
            }

            property.Setter(instance, record.GetValue(ordinal));
        }

        return instance;
    }

    private static bool IsInitOnly(PropertyInfo property) =>
        property.SetMethod!.ReturnParameter.GetRequiredCustomModifiers().Contains(typeof(IsExternalInit));

    private static InvalidOperationException NullNotAllowed(string property) =>
        new($"{typeof(T).Name}.{property}: the column is NULL but the property does not accept null.");
}
