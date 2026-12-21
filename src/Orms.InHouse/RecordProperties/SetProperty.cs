using System.Reflection;

namespace Orms.InHouse.RecordProperties;

// Regular `{ get; set; }`: assigned after construction by the compiled setter.
internal sealed class SetProperty(PropertyInfo info) : MappedProperty(info);
