using Beskar.Memory.Code.NoPrimitiveGenerator.Attributes;

namespace Beskar.Memory.Code.NoPrimitiveGenerator.Tests.Scenarios.Simple;

[NoPrimitive]
public enum TestByteEnum : byte
{
   None = 0
}

[NoPrimitive]
public enum TestSByteEnum : sbyte
{
   None = 0
}

[NoPrimitive(GeneratedName = "CustomShortEnum", ValuePrefix = "Item")]
public enum TestShortEnum : short
{
   None = 0
}

[NoPrimitive]
public enum TestUShortEnum : ushort
{
   None = 0
}
