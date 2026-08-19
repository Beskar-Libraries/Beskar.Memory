# Zero-Allocation UTF-8 & Span Formatting

`Beskar.Memory.Extensions` provides zero-allocation UTF-8 numeric, date, and UUID formatting helpers.

---

## Text & Code Formatting (`ISpanFormattable` in `CodeTextWriter`)

```csharp
Span<char> buffer = stackalloc char[256];
var writer = new CodeTextWriter(buffer);

writer.WriteText("public const int Version = ");
writer.WriteFormatted(10);
writer.WriteLine(";");
```
