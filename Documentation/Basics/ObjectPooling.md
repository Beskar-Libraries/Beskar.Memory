# High-Performance Object Pooling

`Beskar.Memory.Pools` delivers ultra-high-throughput, thread-safe object recycling designed to eliminate multi-threaded contention and garbage collection pauses.

---

## Object Pool Architecture

```mermaid
graph TD
    Thread1["Worker Thread 1"] -- Core Affinity --> Shard1["Shard Pool (Processor Core 0)"]
    Thread2["Worker Thread 2"] -- Core Affinity --> Shard2["Shard Pool (Processor Core 1)"]
    
    subgraph Single Pool Architecture
        HeadSlot["Lock-Free Fast Head Slot (Interlocked CAS)"]
        FallbackQueue["ConcurrentQueue&lt;T&gt; Fallback"]
        HeadSlot -- Empty --> FallbackQueue
    end
```

---

## 1. `ObjectPool<T>` (Lock-Free Fast-Path)

`ObjectPool<T>` features a 2-tier acquisition mechanism:
1. **Tier 1 (Fast-Path)**: Atomic `Interlocked.CompareExchange` on a dedicated head slot. Zero locking, zero queue contention.
2. **Tier 2 (Fallback)**: `ConcurrentQueue<T>` with bounded capacity checks.

```csharp
var pool = new ObjectPool<StringBuilder>(new ObjectPoolOptions<StringBuilder>
{
    InitialSize = 32,
    MaxSize = 1024,
    FactoryFunc = () => new StringBuilder(256),
    ReturnFunc = sb => { sb.Clear(); return true; }
});

// Safe zero-allocation rental scope (auto-returned on dispose)
using (var rental = pool.Rent())
{
    StringBuilder sb = rental.Value;
    sb.Append("High performance string processing");
}
```

---

## 2. `CoreShardedObjectPool<T>` (CPU-Partitioned Pooling)

Designed for multi-core server workloads to completely eliminate cross-core cache line bouncing.

* **Core Affinity**: Masks `Thread.GetCurrentProcessorId()` against power-of-two partitioned shards.
* **Lock Contention**: Zero contention across independent CPU cores.

```csharp
var shardedPool = new CoreShardedObjectPool<MemoryStream>(new ObjectPoolOptions<MemoryStream>
{
    MaxSize = 2048,
    FactoryFunc = () => new MemoryStream(4096),
    ReturnFunc = ms => { ms.SetLength(0); return true; }
}, shardCount: 16);

using var rental = shardedPool.Rent();
MemoryStream stream = rental.Value;
```

---

## 3. `DisposableObjectPool<T>` & `AsyncDisposableObjectPool<T>`

Specialized pools for resources that require deterministic cleanup when dropped, rejected, or during pool teardown.

```csharp
await using var asyncPool = new AsyncDisposableObjectPool<DatabaseConnection>(options);

await using (var rental = asyncPool.Rent())
{
    DatabaseConnection conn = rental.Value;
    await conn.ExecuteAsync("SELECT 1;");
} // Returned back to pool, or asynchronously disposed if pool is full/disposed
```

---

## 4. `PinnedBlockMemoryPool`

A high-performance memory pool managing 4 KB page-pinned memory blocks (`GC.AllocateUninitializedArray<byte>(pinned: true)`).

* **Use Case**: Native interop, socket/driver buffers, and DMA transfers where the garbage collector must never relocate the underlying memory address.

```csharp
var pinnedPool = new PinnedBlockMemoryPool();

using (IMemoryOwner<byte> block = pinnedPool.Rent(4096))
{
    Memory<byte> memory = block.Memory;
    // Memory address is pinned and stable
}
```
