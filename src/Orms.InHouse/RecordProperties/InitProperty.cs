using System.Reflection;

namespace Orms.InHouse.RecordProperties;

// `{ get; init; }`: set by the compiled initializer, so there is nothing else to keep.
internal sealed class InitProperty(PropertyInfo info) : MappedProperty(info);
