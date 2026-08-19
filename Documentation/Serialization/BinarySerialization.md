# High-Performance Binary Serialization Engine

`Beskar.Memory.Serialization` is a zero-allocation, ultra-high-throughput binary serialization engine for .NET.

---

## Architectural Highlights

* **Static Abstract Interface Dispatch**: Implements `ISerializer<T>` with static abstract interface members, removing virtual method dispatch overhead entirely.
* **Compile-Time Incremental Source Generation**: Inspects `[BeskarObject]` annotated classes/structs and generates static formatters at compile time.
* **LEB128 & ZigZag Varint Encoding**: Variable-length compaction of signed and unsigned integers, minimizing payload sizes on the wire.
* **Zero Allocations on Hot Paths**: Directly reads from `SequenceReader<byte>` / `ReadOnlySpan<byte>` and writes into `BufferWriter<byte>` / `Span<byte>`.

---

## Defining Serialized Types

Decorate partial classes or structs with `[BeskarObject]` and declare serialization order using `[BeskarOrder(index)]`:

```csharp
using Beskar.Memory.Serialization.Attributes;

[BeskarObject]
public partial class GameState
{
    [BeskarOrder(0)]
    public ulong MatchId { get; set; }

    [BeskarOrder(1)]
    public int TickRate { get; set; }

    [BeskarOrder(2)]
    public string ServerRegion { get; set; } = string.Empty;

    [BeskarOrder(3)]
    public List<PlayerState> Players { get; set; } = [];
}

[BeskarObject]
public partial struct PlayerState
{
    [BeskarOrder(0)]
    public int PlayerId { get; set; }

    [BeskarOrder(1)]
    public float X { get; set; }

    [BeskarOrder(2)]
    public float Y { get; set; }
}
```

---

## Serialization & Deserialization APIs

### 1. Direct Span Serialization (Zero Allocations)

```csharp
var state = new GameState { MatchId = 998822, TickRate = 128, ServerRegion = "eu-central" };

Span<byte> buffer = stackalloc byte[512];
int written = BeSerializer.Serialize(state, buffer);

// Defensive zero-allocation deserialization
if (BeSerializer.TryDeserialize<GameState>(buffer[..written], out var restoredState))
{
    Console.WriteLine($"Restored match {restoredState.MatchId} with tick {restoredState.TickRate}");
}
```

### 2. Array & BufferWriter Pipelines

```csharp
// Serialize to array
byte[] bytes = BeSerializer.Serialize(state);

// Deserialize from ReadOnlySpan
GameState deserialized = BeSerializer.Deserialize<GameState>(bytes);
```

---

## Polymorphic Unions (`[BeskarUnion]`)

Handle polymorphism and variant packet structures with zero reflection using union tag dispatch:

```csharp
[BeskarObject]
[BeskarUnion(1, typeof(LoginPacket))]
[BeskarUnion(2, typeof(MovementPacket))]
public abstract partial class NetworkPacket;

[BeskarObject]
public partial class LoginPacket : NetworkPacket
{
    [BeskarOrder(0)]
    public string Username { get; set; } = string.Empty;
}

[BeskarObject]
public partial class MovementPacket : NetworkPacket
{
    [BeskarOrder(0)]
    public float VelocityX { get; set; }

    [BeskarOrder(1)]
    public float VelocityY { get; set; }
}
```
