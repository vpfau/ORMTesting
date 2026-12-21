using System.Data.Common;

namespace Orms.InHouse;

// Maps the columns of one result set to the properties of T.
// Build once per reader and pass it to every RecordFactory<T>.Create call. No compilation happens here.
public sealed class ColumnIndex<T> where T : class
{
    // One ordinal per init property, in the order of RecordFactory<T>.InitProperties.
    internal int[] InitOrdinals { get; }

    // One ordinal per regular property, in the order of RecordFactory<T>.SetProperties.
    // -1 when the result set has no such column: the property is skipped.
    internal int[] SetOrdinals { get; }

    private ColumnIndex(int[] initOrdinals, int[] setOrdinals)
    {
        InitOrdinals = initOrdinals;
        SetOrdinals = setOrdinals;
    }

    // Throws if an init property of T has no column in the reader.
    public static ColumnIndex<T> For(DbDataReader reader)
    {
        // column name -> index
        var columns = new Dictionary<string, int>(reader.FieldCount, StringComparer.OrdinalIgnoreCase);
        for (var i = 0; i < reader.FieldCount; i++)
            columns.TryAdd(reader.GetName(i).TrimEnd(), i);

        var initProperties = RecordFactory<T>.InitProperties;
        var initOrdinals = new int[initProperties.Length];
        for (var i = 0; i < initProperties.Length; i++)
        {
            var property = initProperties[i];
            initOrdinals[i] = columns.TryGetValue(property.Name, out var ordinal)
                ? ordinal
                : throw new InvalidOperationException(
                    $"{typeof(T).Name}.{property.Name}: the result has no column '{property.Name}'.");
        }

        var setProperties = RecordFactory<T>.SetProperties;
        var setOrdinals = new int[setProperties.Length];
        for (var i = 0; i < setProperties.Length; i++)
            setOrdinals[i] = columns.GetValueOrDefault(setProperties[i].Name, -1);

        return new ColumnIndex<T>(initOrdinals, setOrdinals);
    }
}
