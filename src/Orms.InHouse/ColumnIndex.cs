using System.Data;
using Orms.InHouse.RecordProperties;

namespace Orms.InHouse;

// Maps the columns of one result set to the properties of T.
// Build once per reader and pass it to every RecordFactory<T>.Create call. No compilation happens here.
public sealed class ColumnIndex<T> where T : class
{
    // One ordinal per init property, in the order of RecordFactory<T>.InitProperties.
    // RecordFactory<T>.InitProperties -> index at IDataRecord
    internal int[] InitOrdinals { get; }

    // Regular properties that have a column in this result set.
    // RecordFactory<T>.SetProperties -> index at IDataRecord and its setter
    internal (int Ordinal, SetProperty<T> Property)[] Setters { get; }

    private ColumnIndex(int[] initOrdinals, (int, SetProperty<T>)[] setters)
    {
        InitOrdinals = initOrdinals;
        Setters = setters;
    }

    // Throws if an init property of T has no column in the record.
    public static ColumnIndex<T> For(IDataRecord record)
    {
        // column name -> index
        var columns = new Dictionary<string, int>(record.FieldCount, StringComparer.OrdinalIgnoreCase);
        for (var i = 0; i < record.FieldCount; i++)
            columns.TryAdd(record.GetName(i).TrimEnd(), i);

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

        var setters = new List<(int, SetProperty<T>)>();
        foreach (var property in RecordFactory<T>.SetProperties)
        {
            if (columns.TryGetValue(property.Name, out var ordinal))
                setters.Add((ordinal, property));
        }

        return new ColumnIndex<T>(initOrdinals, setters.ToArray());
    }
}
