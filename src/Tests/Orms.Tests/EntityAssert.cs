using Xunit;

namespace Orms.Tests;

// Compares entities by their simple properties (numbers, strings, dates, enums). Collections are ignored.
internal static class EntityAssert
{
    public static void SameRows<T>(IReadOnlyList<T> expected, IReadOnlyList<T> actual)
    {
        Assert.Equal(expected.Count, actual.Count);

        for (var i = 0; i < expected.Count; i++)
            SameRow(expected[i], actual[i], $"[{i}]");
    }

    public static void SameRow<T>(T? expected, T? actual, string where = "")
    {
        Assert.NotNull(expected);
        Assert.NotNull(actual);

        foreach (var property in typeof(T).GetProperties()
                     .Where(p => p.PropertyType.IsValueType || p.PropertyType == typeof(string)))
        {
            var e = property.GetValue(expected);
            var a = property.GetValue(actual);
            Assert.True(Equals(e, a), $"{typeof(T).Name}{where}.{property.Name}: expected '{e}', actual '{a}'");
        }
    }
}
