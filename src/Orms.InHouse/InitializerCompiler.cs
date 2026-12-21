using System.Data.Common;
using System.Linq.Expressions;
using Orms.InHouse.RecordProperties;

namespace Orms.InHouse;

// Compiles (reader, ordinals) => new T { InitProp1 = <read column>, InitProp2 = <read column> }
internal static class InitializerCompiler<T> where T : class
{
    public static Func<DbDataReader, int[], T> Compile(InitProperty[] initProperties)
    {
        var reader = Expression.Parameter(typeof(DbDataReader), "reader");
        var ordinals = Expression.Parameter(typeof(int[]), "ordinals");

        var binds = initProperties.Select((property, i) =>
        {
            var ordinal = Expression.ArrayIndex(ordinals, Expression.Constant(i));
            return (MemberBinding)Expression.Bind(
                property.Info, ColumnReader.Read(reader, ordinal, property, typeof(T).Name));
        });

        var init = Expression.MemberInit(Expression.New(typeof(T)), binds);

        return Expression.Lambda<Func<DbDataReader, int[], T>>(init, reader, ordinals).Compile();
    }
}
