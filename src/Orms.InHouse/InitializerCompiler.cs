using System.Data;
using System.Linq.Expressions;
using System.Reflection;
using Orms.InHouse.RecordProperties;

namespace Orms.InHouse;

// Compiles (record, ordinals) => new T { InitProp1 = Read(...), InitProp2 = Read(...) }
internal static class InitializerCompiler<T> where T : class
{
    public static Func<IDataRecord, int[], T> Compile(InitProperty[] initProperties)
    {
        var record = Expression.Parameter(typeof(IDataRecord), "record");
        var ordinals = Expression.Parameter(typeof(int[]), "ordinals");
        var readMethod = typeof(InitializerCompiler<T>).GetMethod(nameof(Read), BindingFlags.NonPublic | BindingFlags.Static)!;

        var binds = initProperties.Select((property, i) =>
        {
            // Read<PropertyType>(record, ordinals[i], AllowsNull, Name)
            var read = Expression.Call(
                readMethod.MakeGenericMethod(property.PropertyType),
                record,
                Expression.ArrayIndex(ordinals, Expression.Constant(i)),
                Expression.Constant(property.AllowsNull),
                Expression.Constant(property.Name));

            return (MemberBinding)Expression.Bind(property.Info, read);
        });

        var init = Expression.MemberInit(Expression.New(typeof(T)), binds);

        return Expression.Lambda<Func<IDataRecord, int[], T>>(init, record, ordinals).Compile();
    }

    // Called from the compiled initializer, once per init property per row.
    internal static TValue Read<TValue>(IDataRecord record, int ordinal, bool allowsNull, string property)
    {
        if (record.IsDBNull(ordinal))
            return allowsNull ? default! : throw NullNotAllowed(property);

        return (TValue)record.GetValue(ordinal);
    }
    
    private static InvalidOperationException NullNotAllowed(string property) =>
        new($"{typeof(T).Name}.{property}: the column is NULL but the property does not accept null.");
}
