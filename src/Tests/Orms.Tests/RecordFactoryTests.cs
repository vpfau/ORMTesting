using System.Data;
using Orms.Domain.Entities;
using Orms.InHouse;
using Shouldly;
using Xunit;

namespace Orms.Tests;

// RecordFactory and everything under it (ColumnIndex, the compilers, ColumnReader), without a database:
// DataTable.CreateDataReader() gives a DbDataReader over in-memory rows.
public class RecordFactoryTests
{
    public sealed class Sample
    {
        public int Id { get; set; }
        public required string Name { get; init; }
        public required int Quantity { get; init; }
        public string? Note { get; set; } = "default";
        public decimal? Price { get; set; }
        public OrderStatus Status { get; set; }
        public OrderStatus? NextStatus { get; set; }
    }

    public sealed class NotNullRegular
    {
        public string Name { get; set; } = "";
    }

    public sealed class OnlyInit
    {
        public required int Id { get; init; }
        public required string Name { get; init; }
    }

    public sealed class OnlyRegular
    {
        public int Id { get; set; }
        public string? Name { get; set; }
    }

    private static readonly (string, Type)[] SampleColumns =
    [
        ("Id", typeof(int)), ("Name", typeof(string)), ("Quantity", typeof(int)), ("Note", typeof(string)),
        ("Price", typeof(decimal)), ("Status", typeof(int)), ("NextStatus", typeof(int))
    ];

    private static DataTableReader Reader((string Name, Type Type)[] columns, params object?[][] rows)
    {
        var table = new DataTable();
        foreach (var (name, type) in columns)
            table.Columns.Add(name, type);
        foreach (var row in rows)
            table.Rows.Add(row.Select(value => value ?? DBNull.Value).ToArray());

        var reader = table.CreateDataReader();
        reader.Read();
        return reader;
    }

    [Fact]
    public void Create_MapsInitAndRegularProperties()
    {
        using var reader = Reader(SampleColumns, [7, "Ann", 3, "hi", 12.5m, 2, 1]);

        var sample = RecordFactory<Sample>.Create(reader);

        sample.Id.ShouldBe(7);
        sample.Name.ShouldBe("Ann");
        sample.Quantity.ShouldBe(3);
        sample.Note.ShouldBe("hi");
        sample.Price.ShouldBe(12.5m);
        sample.Status.ShouldBe(OrderStatus.Shipped);
        sample.NextStatus.ShouldBe(OrderStatus.Paid);
    }

    [Fact]
    public void Create_NullInNullableProperties_GivesNull()
    {
        using var reader = Reader(SampleColumns, [7, "Ann", 3, null, null, 0, null]);

        var sample = RecordFactory<Sample>.Create(reader);

        sample.Note.ShouldBeNull();
        sample.Price.ShouldBeNull();
        sample.NextStatus.ShouldBeNull();
    }

    [Fact]
    public void Create_NullInNonNullableInitProperty_Throws()
    {
        using var reader = Reader(SampleColumns, [7, null, 3, "hi", 1m, 0, null]);

        var error = Should.Throw<InvalidOperationException>(() => RecordFactory<Sample>.Create(reader));

        error.Message.ShouldContain("Sample.Name");
    }

    [Fact]
    public void Create_NullInNonNullableRegularProperty_Throws()
    {
        using var reader = Reader([("Name", typeof(string))], new object?[] { null });

        var error = Should.Throw<InvalidOperationException>(() => RecordFactory<NotNullRegular>.Create(reader));

        error.Message.ShouldContain("NotNullRegular.Name");
    }

    [Fact]
    public void Create_NullInNonNullableValueTypeProperty_Throws()
    {
        using var reader = Reader(SampleColumns, [null, "Ann", 3, "hi", 1m, 0, null]);

        Should.Throw<InvalidOperationException>(() => RecordFactory<Sample>.Create(reader))
            .Message.ShouldContain("Sample.Id");
    }

    [Fact]
    public void Create_MissingColumnForInitProperty_Throws()
    {
        using var reader = Reader([("Id", typeof(int)), ("Name", typeof(string))], [1, "Ann"]);

        Should.Throw<InvalidOperationException>(() => RecordFactory<Sample>.Create(reader))
            .Message.ShouldContain("Quantity");
    }

    [Fact]
    public void Create_MissingColumnForRegularProperty_LeavesTheDefault()
    {
        using var reader = Reader([("Name", typeof(string)), ("Quantity", typeof(int))], ["Ann", 3]);

        var sample = RecordFactory<Sample>.Create(reader);

        sample.Name.ShouldBe("Ann");
        sample.Note.ShouldBe("default");
        sample.Id.ShouldBe(0);
    }

    [Fact]
    public void Create_ColumnNamesIgnoreCaseAndTrailingSpaces()
    {
        using var reader = Reader([("id", typeof(int)), ("NAME ", typeof(string))], [5, "Ann"]);

        var result = RecordFactory<OnlyInit>.Create(reader);

        result.Id.ShouldBe(5);
        result.Name.ShouldBe("Ann");
    }

    [Fact]
    public void Create_ExtraColumns_AreIgnored()
    {
        using var reader = Reader([("Id", typeof(int)), ("Unknown", typeof(int)), ("Name", typeof(string))], [5, 99, "Ann"]);

        var result = RecordFactory<OnlyRegular>.Create(reader);

        result.Id.ShouldBe(5);
        result.Name.ShouldBe("Ann");
    }

    [Fact]
    public void Create_OnlyInitProperties()
    {
        using var reader = Reader([("Id", typeof(int)), ("Name", typeof(string))], [5, "Ann"]);

        var result = RecordFactory<OnlyInit>.Create(reader);

        result.Id.ShouldBe(5);
        result.Name.ShouldBe("Ann");
    }

    [Fact]
    public void Create_OnlyRegularProperties()
    {
        using var reader = Reader([("Id", typeof(int)), ("Name", typeof(string))], [5, null]);

        var result = RecordFactory<OnlyRegular>.Create(reader);

        result.Id.ShouldBe(5);
        result.Name.ShouldBeNull();
    }

    [Fact]
    public void Create_OneIndexForManyRows_GivesTheSameAsAnIndexPerRow()
    {
        var columns = new[] { ("Id", typeof(int)), ("Name", typeof(string)) };
        var rows = new[] { new object?[] { 1, "A" }, [2, null], [3, "C"] };

        using var shared = Reader(columns, rows);
        var index = ColumnIndex<OnlyRegular>.For(shared);
        var withSharedIndex = new List<OnlyRegular>();
        do withSharedIndex.Add(RecordFactory<OnlyRegular>.Create(shared, index));
        while (shared.Read());

        using var perRow = Reader(columns, rows);
        var withIndexPerRow = new List<OnlyRegular>();
        do withIndexPerRow.Add(RecordFactory<OnlyRegular>.Create(perRow));
        while (perRow.Read());

        withSharedIndex.ShouldBeEquivalentTo(withIndexPerRow);
        withSharedIndex.Select(r => r.Id).ShouldBe([1, 2, 3]);
        withSharedIndex[1].Name.ShouldBeNull();
    }
}
