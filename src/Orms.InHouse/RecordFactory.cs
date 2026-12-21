using System.Data.Common;
using System.Reflection;
using System.Runtime.CompilerServices;
using Orms.InHouse.RecordProperties;

namespace Orms.InHouse;

// Creates T from a DbDataReader. Everything that depends only on T is built once, in the static constructor.
public static class RecordFactory<T> where T : class
{
    // ReSharper disable once StaticMemberInGenericType
    internal static readonly InitProperty[] InitProperties;
    internal static readonly SetProperty[] SetProperties;

    // (reader, ordinals) => new T { InitProp1 = <read column>, InitProp2 = <read column> }
    private static readonly Func<DbDataReader, int[], T> Initializer;

    // (instance, reader, ordinals) => { instance.Prop1 = <read column>; ... }
    private static readonly Action<T, DbDataReader, int[]> Setter;

    static RecordFactory()
    {
        var properties = typeof(T)
            .GetProperties(BindingFlags.Instance | BindingFlags.Public)
            .Where(p => p.SetMethod is { IsPublic: true })
            .ToArray();

        InitProperties = properties.Where(IsInitOnly).Select(p => new InitProperty(p)).ToArray();
        SetProperties = properties.Where(p => !IsInitOnly(p)).Select(p => new SetProperty(p)).ToArray();
        Initializer = InitializerCompiler<T>.Compile(InitProperties);
        Setter = SetterCompiler<T>.Compile(SetProperties);
    }

    // Single row: the index is built inside. Many rows: build the index once and pass it.
    public static T Create(DbDataReader reader, ColumnIndex<T>? index = null)
    {
        index ??= ColumnIndex<T>.For(reader);

        var instance = Initializer(reader, index.InitOrdinals);
        Setter(instance, reader, index.SetOrdinals);
        return instance;
    }

    private static bool IsInitOnly(PropertyInfo property) =>
        property.SetMethod!.ReturnParameter.GetRequiredCustomModifiers().Contains(typeof(IsExternalInit));
}
