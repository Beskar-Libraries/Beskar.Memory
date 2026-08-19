# Roslyn Incremental Source Generators

`Beskar.Memory` ships with dedicated Roslyn incremental source generators designed to shift runtime reflection and string formatting overhead to compile time.

---

## 1. TypeIdGenerator (`Beskar.Memory.Code.TypeIdGenerator`)

Generates strongly-typed, zero-allocation ID record structs wrapping primitive types (`Guid`, `int`, `long`, `string`).

```csharp
using Beskar.Memory.Code.TypeIdGenerator.Attributes;

[GenerateTypeId<Guid>]
public readonly partial record struct OrderId;

[GenerateTypeId<int>]
public readonly partial record struct UserId;
```

**Generated Features:**
* Strongly typed wrapper ensuring you never accidentally pass a `UserId` where an `OrderId` is expected.
* Zero-allocation `ISpanFormattable` and `IUtf8SpanFormattable` implementations.
* JSON serialization converter attributes.
* Fast hash codes and equality comparisons.

---

## 2. EnumGenerator (`Beskar.Memory.Code.EnumGenerator`)

Generates high-speed, zero-allocation enum parsers, fast string representations, and value validation checks without boxing or reflection.

```csharp
using Beskar.Memory.Code.EnumGenerator.Attributes;

[GenerateEnumExtensions]
public enum OrderStatus
{
    Pending,
    Processing,
    Completed,
    Cancelled
}
```

**Generated Methods:**
* `OrderStatusExtensions.FastToString(this OrderStatus status)`: Zero-allocation string representation.
* `OrderStatusExtensions.TryParseFast(ReadOnlySpan<char> text, out OrderStatus status)`: High-speed span parser.
* `OrderStatusExtensions.IsDefinedFast(this OrderStatus status)`: O(1) defined validation.

---

## 3. PacketGenerator (`Beskar.Memory.Code.PacketGenerator`)

Generates high-performance binary packet framing, serialization dispatch tables, and packet registries for real-time networking protocols.

---

## 4. ObserveGenerator (`Beskar.Memory.Code.ObserveGenerator`)

Generates zero-allocation telemetry extension methods for `System.Diagnostics.Activity` and `System.Diagnostics.Metrics`.
