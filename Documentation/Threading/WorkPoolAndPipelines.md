# Asynchronous Threading, WorkPool & Execution Pipelines

`Beskar.Memory.Threading` provides bounded actor-model worker queues and concurrent execution pipelines.

---

## 1. `WorkPool` (Bounded Async Actor Queue)

A high-performance worker pool backed by `System.Threading.Channels` and lightweight synchronization using `System.Threading.Lock`.

* **Bounded Capacity**: Backpressure management using `BoundedChannelFullMode`.
* **Zero-Allocation Execution**: Internal task wrapping for both synchronous and asynchronous callbacks.
* **Graceful Completion & Teardown**: Async draining and exception aggregation.

```csharp
var pool = new WorkPool(new WorkPoolOptions
{
    Capacity = 10000,
    MaxDegreeOfParallelism = 8,
    FullMode = BoundedChannelFullMode.Wait
});

// Enqueue async work
Task<int> resultTask = pool.Enqueue(async ct =>
{
    await Task.Delay(10, ct);
    return 42;
});

int result = await resultTask;

// Gracefully drain all tasks
await pool.Complete();
```

---

## 2. `HandlerPipeline<TContext>` (Thread-Safe Event Execution)

Executes synchronous and asynchronous handlers with fine-grained error control and parallel execution strategies.

### Execution Strategies
1. **`SequentialStopOnError`**: Executes handlers in order; stops on the first exception.
2. **`SequentialContinueOnError`**: Executes all handlers, aggregating exceptions into an `AggregateException`.
3. **`Parallel`**: Executes handlers concurrently across the thread pool and awaits full completion.

```csharp
var pipeline = new HandlerPipeline<MessageContext>();

// Register handlers
using var sub1 = pipeline.Add(async (ctx, ct) =>
{
    Console.WriteLine($"Handler 1: {ctx.Message}");
});

using var sub2 = pipeline.Add((ctx, ct) =>
{
    Console.WriteLine($"Handler 2: {ctx.Message}");
    return ValueTask.CompletedTask;
});

// Execute with parallel strategy
await pipeline.ExecuteAsync(new MessageContext { Message = "Hello Pipeline!" }, HandlerExecutionStrategy.Parallel);
```
