<p align="center">
   <img src="https://raw.githubusercontent.com/Beskar-Libraries/Beskar.Memory/master/Resources/banner.png" alt="Beskar.Memory" width="100%" />
</p>
<p align="center">
   Fast, <code>.NET 10</code> native, ultra-high-performance, zero-allocation memory and serialization suite.<br/>
   Built for modern <code>C#</code> with lock-free pools, SIMD bitsets, stack-safe buffer writers, and Roslyn source generators.<br/>
   No external runtime dependencies.<br/><br/>
   <a href="#about">About</a>
   ·
   <a href="#quick-start">Quick Start</a>
   ·
   <a href="#nuget-packages-overview">Packages</a>
   ·
   <a href="#api-overview">API Overview</a>
   ·
   <a href="#roslyn-source-generators">Source Generators</a>
   ·
   <a href="#documentation">Documentation</a>
   ·
   <a href="#key-aspects">Key Aspects</a>
</p>
<br/>

---
<br/>

![.NET 10](https://img.shields.io/badge/.NET-10.0-blueviolet)
![Code Poetry](https://img.shields.io/badge/code-is_poetry-orange)
![Issues](https://img.shields.io/github/issues/Beskar-Libraries/Beskar.Memory)
![Repo Size](https://img.shields.io/github/repo-size/Beskar-Libraries/Beskar.Memory.svg)
[![License: MITNC-1.1](https://img.shields.io/badge/License-MITNC--1.1-red.svg)](https://github.com/Beskar-Libraries/Beskar.Memory/blob/master/LICENSE.md)

## About

Main reasons why you should consider using `Beskar.Memory` for your next high-performance or low-latency .NET service:

- Made with passion and love for the craft.
- Built for modern **`.NET 10`** and `C#` to eliminate garbage collection pauses and maximize CPU-cache efficiency on hot execution paths.
- **Zero & Near-Zero Allocations**: Reusable array-backed rentals (`SpanOwner<T>`, `MemoryOwner<T>`), modulo-free ring buffers (`CircularBuffer<T>`), and stack-only buffer writers (`BufferWriter<T>`, `ByteWriter`).
- **Hardware Acceleration**: Bitwise flag structures (`PackedBools8/16/32/64`, `Flags128`, `Flags256` via C# 12 `[InlineArray]`) and single-instruction SIMD scanning with `SearchValues<byte>`.
- **Lock-Free & CPU-Sharded Object Pooling**: Concurrent thread-safe object pools (`ObjectPool<T>`) featuring atomic `Interlocked.CompareExchange` fast-path head slots and CPU core-partitioned sharding (`CoreShardedObjectPool<T>`) to eliminate cross-core cache line bouncing.
- **Static Abstract Binary Serialization**: Ultra-high-speed binary serialization engine (`BeSerializer`) leveraging static abstract interface dispatch (`ISerializer<T>`), ZigZag/LEB128 variable-length integer compaction, and polymorphic union tag routing (`[BeskarUnion]`).
- **Roslyn Incremental Source Generators**: Compile-time generation for type-safe record IDs (`[GenerateTypeId]`), lightning-fast zero-allocation enum parsers (`[GenerateEnumExtensions]`), binary packet framing (`[GeneratePacket]`), and telemetry activity metrics (`[GenerateObserve]`).
- **No external runtime dependencies** besides .NET.

---

## NuGet packages overview

| Package / Project | Description | NuGet Link |
| :--- | :--- | :--- |
| **Beskar.Memory** | Core low-allocation primitives: lock-free pools, ring buffers, hardware bitsets, stack-safe buffer writers, and SIMD binary readers. | [![NuGet Version](https://img.shields.io/nuget/v/Beskar.Memory.svg)](https://www.nuget.org/packages/Beskar.Memory/) |
| **Beskar.Memory.Serialization** | Zero-allocation, ultra-high-performance binary serialization engine utilizing static abstract interface dispatch. | [![NuGet Version](https://img.shields.io/nuget/v/Beskar.Memory.Serialization.svg)](https://www.nuget.org/packages/Beskar.Memory.Serialization/) |
| **Beskar.Memory.Code** | High-performance Roslyn Source Generator infrastructure: symbol caching, diagnostic reporting, and indentation text writers. | [![NuGet Version](https://img.shields.io/nuget/v/Beskar.Memory.Code.svg)](https://www.nuget.org/packages/Beskar.Memory.Code/) |
| **Beskar.Memory.Code.TypeIdGenerator** | Incremental source generator producing strongly-typed, zero-allocation ID record structs. | [![NuGet Version](https://img.shields.io/nuget/v/Beskar.Memory.Code.TypeIdGenerator.svg)](https://www.nuget.org/packages/Beskar.Memory.Code.TypeIdGenerator/) |
| **Beskar.Memory.Code.EnumGenerator** | Incremental source generator producing zero-allocation enum string formatters, span parsers, and validation checks. | [![NuGet Version](https://img.shields.io/nuget/v/Beskar.Memory.Code.EnumGenerator.svg)](https://www.nuget.org/packages/Beskar.Memory.Code.EnumGenerator/) |
| **Beskar.Memory.Code.PacketGenerator** | Incremental source generator for real-time binary packet framing, registry routing, and fast serialization. | [![NuGet Version](https://img.shields.io/nuget/v/Beskar.Memory.Code.PacketGenerator.svg)](https://www.nuget.org/packages/Beskar.Memory.Code.PacketGenerator/) |
| **Beskar.Memory.Code.ObserveGenerator** | Incremental source generator providing zero-allocation telemetry extension methods for Activity and Metrics. | [![NuGet Version](https://img.shields.io/nuget/v/Beskar.Memory.Code.ObserveGenerator.svg)](https://www.nuget.org/packages/Beskar.Memory.Code.ObserveGenerator/) |

---

## Quick Start

`Beskar.Memory` provides 3 distinct levels of abstraction depending on your application needs.

### 1. Bare-Metal Memory Primitives (Stack-Safe & Zero GC)
> **What it's worth:** Maximum speed and zero heap allocations for hot paths. Stack-allocated buffers that dynamically grow onto `ArrayPool<T>` only when capacity overflows.

```csharp
using Beskar.Memory.Writers;
using Beskar.Memory.Buffers;
using System.Buffers;

// 1. Stack-allocated ByteWriter (Zero heap allocation on common paths)
Span<byte> initialBuffer = stackalloc byte[256];
using var writer = new ByteWriter(initialBuffer);

writer.WriteLittleEndian<int>(42);
writer.WriteBigEndian<ulong>(999888777UL);
writer.WriteFormatted(Guid.NewGuid(), "D");
writer.WriteBytes([0xDE, 0xAD, 0xBE, 0xEF]); // C# 13 params ReadOnlySpan

// 2. High-speed ByteReader with SIMD Delimiter Scanning
var reader = new ByteReader(writer.WrittenSpan);
int intVal = reader.ReadLittleEndian<int>();
ulong ulongVal = reader.ReadBigEndian<ulong>();

var delimiters = SearchValues.Create([(byte)'-', (byte)':']);
if (reader.TryReadToAny(out ReadOnlySpan<byte> token, delimiters, out byte matchedDelimiter))
{
    Console.WriteLine($"Read token of length {token.Length}, matched delimiter '{(char)matchedDelimiter}'");
}
```

### 2. High-Throughput Lock-Free & Core-Sharded Object Pooling
> **What it's worth:** Eliminates multi-threaded contention and cache-line bouncing with atomic CAS fast-paths and CPU-core partitioned sharding.

```csharp
using Beskar.Memory.Pools;

// CPU-partitioned sharded pool (1 shard per core)
var pool = new CoreShardedObjectPool<MemoryStream>(new ObjectPoolOptions<MemoryStream>
{
    MaxSize = 2048,
    FactoryFunc = () => new MemoryStream(4096),
    ReturnFunc = ms => { ms.SetLength(0); return true; }
}, shardCount: 16);

// Safe rental scope automatically returned upon disposal
using (var rental = pool.Rent())
{
    MemoryStream stream = rental.Value;
    stream.Write("High speed streaming data"u8);
}
```

---

## API Overview

`Beskar.Memory` covers core systems programming disciplines:

### Low-Level Memory & Buffer Primitives
* **`SpanOwner<T>`**: Stack-only `ref struct` wrapper for temporary `ArrayPool<T>` rentals.
* **`MemoryOwner<T>`**: Heap-allocated `IDisposable` buffer rental for async flows.
* **`BufferWriter<T>`**: Auto-growing stack writer supporting arbitrary item types `T`.
* **`ByteWriter`**: Binary and UTF-8 encoding engine with endianness and `IUtf8SpanFormattable` support.
* **`ByteReader`**: Contiguous and `ReadOnlySequence<byte>` binary reader with SIMD `SearchValues<byte>` scanning.
* **`CircularBuffer<T>`**: Modulo-free ring buffer with branchless wrap-around indexing and `TwoSpan<T>` views.

### Hardware Acceleration & Bitsets
* **`PackedBools8/16/32/64`**: Bitmask flag structures with branchless indexers and single-cycle CPU `POPCNT` popcount.
* **`Flags128` & `Flags256`**: Stack-allocated bitsets backed by C# 12 `[InlineArray(N)]` attributes over 64-bit segments.

### Threading & Concurrency
* **`WorkPool`**: Bounded, channel-backed asynchronous actor work queue with graceful teardown.
* **`HandlerPipeline<TContext>`**: Thread-safe event dispatcher supporting `SequentialStopOnError`, `SequentialContinueOnError`, and `Parallel` execution strategies.
* **`System.Threading.Lock`**: Modern C# 13 lightweight locking across all thread-safe primitives.

---

## Roslyn Source Generators

`Beskar.Memory` includes incremental source generators to eliminate reflection overhead at startup and runtime:

* **`[GenerateTypeId<T>]` (`TypeIdGenerator`)**: Generates type-safe record structs wrapping primitive keys (`Guid`, `int`, `long`, `string`) with zero-allocation `ISpanFormattable` and `IUtf8SpanFormattable` implementations.
* **`[GenerateEnumExtensions]` (`EnumGenerator`)**: Generates zero-allocation enum string conversion (`FastToString`), span parsing (`TryParseFast`), and fast validation (`IsDefinedFast`).
* **`[BeskarObject]` (`SerializationGenerator`)**: Generates compile-time binary serializers implementing `ISerializer<T>` with static abstract interface dispatch.
* **`[GeneratePacket]` (`PacketGenerator`)**: Compiles binary packet wire framing and registry routing tables.
* **`[GenerateObserve]` (`ObserveGenerator`)**: Compiles zero-allocation `Activity` and `Metrics` telemetry hooks.

---

## Documentation

Detailed documentation and architectural guides for `Beskar.Memory`:

- [**Memory Primitives Guide**](Documentation/Basics/MemoryPrimitives.md): In-depth guide on `BufferWriter<T>`, `ByteWriter`, `ByteReader`, `SpanOwner<T>`, and `CircularBuffer<T>`.
- [**Object Pooling Guide**](Documentation/Basics/ObjectPooling.md): Lock-free fast-path pooling, CPU-core sharded partitioning, and `PinnedBlockMemoryPool`.
- [**Hardware Bitsets Guide**](Documentation/Basics/HardwareBitsets.md): `PackedBools` and `Flags128`/`Flags256` inline arrays.
- [**Binary Serialization Guide**](Documentation/Serialization/BinarySerialization.md): `BeSerializer`, `ISerializer<T>`, Varint/ZigZag compaction, and polymorphic unions.
- [**Source Generators Guide**](Documentation/Generators/SourceGenerators.md): `TypeIdGenerator`, `EnumGenerator`, `PacketGenerator`, and `ObserveGenerator`.
- [**Threading & Pipelines Guide**](Documentation/Threading/WorkPoolAndPipelines.md): `WorkPool` actor queues, `HandlerPipeline`, and `System.Threading.Lock`.
- [**UTF-8 & Formatting Guide**](Documentation/Extensions/Utf8AndFormatting.md): Zero-allocation `IUtf8SpanFormattable` and `ISpanFormattable` formatting.

---

## Key Aspects

- **.NET 10 Native**: Built for modern .NET 10, C# 13/14 language features (`params ReadOnlySpan<T>`, `allows ref struct` anti-constraints, `[InlineArray]`, and `System.Threading.Lock`).
- **Zero GC Overhead**: Every hot-path API accepts destination spans or returns stack-bound rental scopes (`SpanOwner<T>`, `ByteWriter`, `BufferWriter<T>`).
- **SIMD & Intrinsics Acceleration**: Leverages `SearchValues<byte>`, `BitOperations.PopCount`, and CPU registers for maximum hardware throughput.
- **Reflection-Free Codegen**: Full compile-time Roslyn code generation guarantees instant startup performance and NativeAOT trim compatibility.
- **No External Dependencies**: Pure, self-contained, enterprise-grade C# code.

---

## License

Beskar.Memory is free, source-available software licensed under the [MIT + No Capture License (MITNC-1.1)](https://github.com/Beskar-Libraries/Beskar.Memory/blob/master/LICENSE.md).

Disclaimer: Beskar.Memory is an independent, free, source-available software project and is not affiliated with, endorsed by, or sponsored by The Walt Disney Company or Lucasfilm Ltd.
