# Memory Primitives & Buffer Utilities

`Beskar.Memory` provides a suite of stack-safe, zero-allocation memory primitives and buffer utilities designed to eliminate garbage collection overhead and optimize CPU cache line utilization in hot execution paths.

---

## Architecture & Primitives Overview

```mermaid
graph TD
    SpanOwner["SpanOwner&lt;T&gt; (Stack-safe Rented Span)"] --> ArrayPool["System.Buffers.ArrayPool&lt;T&gt;"]
    MemoryOwner["MemoryOwner&lt;T&gt; (Heap-allocated Rented Memory)"] --> ArrayPool
    BufferWriter["BufferWriter&lt;T&gt; (Auto-growing Span Writer)"] --> SpanOwner
    BufferWriter --> MemoryOwner
    ByteWriter["ByteWriter (Binary & UTF-8 Writer)"] --> BufferWriter
    ByteReader["ByteReader (Contiguous & Sequence Reader)"] --> SearchValues["SIMD SearchValues&lt;byte&gt;"]
    CircularBuffer["CircularBuffer&lt;T&gt; (Modulo-free Ring Buffer)"] --> MemoryOwner
```

---

## 1. `SpanOwner<T>` and `MemoryOwner<T>`

High-performance disposable wrappers around `ArrayPool<T>.Shared` rentals.

### `SpanOwner<T>` (Stack-Only `ref struct`)
* **Purpose**: Safe rental of memory buffers within synchronous scopes with deterministic return upon disposal.
* **Zero GC Allocation**: Operates purely on the stack without allocating wrapper objects on the heap.

```csharp
// Rent a fast buffer with automatic cleanup
using var owner = SpanOwner<byte>.Allocate(512);
Span<byte> span = owner.Span;

// Fill and process
span.Fill(0xAA);
```

### `MemoryOwner<T>` (Heap-allocated `IDisposable`)
* **Purpose**: Suitable for asynchronous methods, cross-task passing, and long-lived storage.

```csharp
// Rent for async pipeline
using var memoryOwner = new MemoryOwner<byte>(1024);
Memory<byte> memory = memoryOwner.Memory;
await stream.WriteAsync(memory);
```

---

## 2. `BufferWriter<T>`

A stack-only, auto-growing buffer writer that starts on an initial stack-allocated span and seamlessly transitions to pooled memory only if capacity is exceeded.

```csharp
// Start with a stack-allocated buffer (zero heap allocation for common paths)
Span<byte> initialBuffer = stackalloc byte[256];
using var writer = new BufferWriter<byte>(initialBuffer);

// Add items or write spans
writer.Add(0x01);
writer.Write([0x02, 0x03, 0x04]);

// If data exceeds 256 bytes, it automatically rents from ArrayPool<byte>.Shared
writer.Write(new byte[1000]);

ReadOnlySpan<byte> written = writer.WrittenSpan;
```

---

## 3. `ByteWriter` & `ByteReader`

Stack-only binary encoding and decoding engines supporting endianness-aware primitives, raw character recasting, UTF-8 strings, and SIMD `SearchValues<byte>` scanning.

### `ByteWriter` Usage

```csharp
Span<byte> buffer = stackalloc byte[128];
using var writer = new ByteWriter(buffer);

// Endianness-aware writes
writer.WriteLittleEndian<int>(42);
writer.WriteBigEndian<ulong>(123456789UL);

// Zero-allocation UTF-8 formattables
writer.WriteFormatted(Guid.NewGuid());
writer.WriteFormatted(DateTime.UtcNow, "O");

// C# 13 params ReadOnlySpan support
writer.WriteBytes([0xDE, 0xAD, 0xBE, 0xEF]);
```

### `ByteReader` Usage (Contiguous Span or Fragmented `ReadOnlySequence<byte>`)

```csharp
var reader = new ByteReader(writer.WrittenSpan);

// Read endianness values
int value = reader.ReadLittleEndian<int>();
ulong bigEndianValue = reader.ReadBigEndian<ulong>();

// Delimiter scanning using SIMD SearchValues<byte>
var delimiters = SearchValues.Create([(byte)',', (byte)';', (byte)'\n']);
if (reader.TryReadToAny(out ReadOnlySpan<byte> token, delimiters, out byte matched))
{
    Console.WriteLine($"Token: {Encoding.UTF8.GetString(token)}, Delimiter: {(char)matched}");
}
```

---

## 4. `CircularBuffer<T>` & `CircularBufferSlim<T>`

A branch-optimized ring buffer that replaces expensive modulo division (`% Capacity`) with branchless bitwise operations or conditional subtractions.

```csharp
// Create ring buffer of capacity 16
using var ringBuffer = new CircularBuffer<int>(16);

for (int i = 0; i < 20; i++)
{
    ringBuffer.PushBack(i); // Automatically overwrites oldest elements when full
}

// Access without array copying via TwoSpan<T>
TwoSpan<int> segments = ringBuffer.AsTwoSpan();
foreach (ref var item in segments)
{
    Console.WriteLine(item);
}
```
