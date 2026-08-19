# Hardware-Accelerated Bitsets & Packed Booleans

`Beskar.Memory.Flags` provides compact bitset structures that pack multiple boolean flags into native CPU register primitives and C# 12 inline arrays.

---

## 1. `PackedBools8` / `PackedBools16` / `PackedBools32` / `PackedBools64`

Dense boolean bitmasks packed into `byte`, `ushort`, `uint`, and `ulong` integer values.

### Key Features
* **O(1) Branchless Operations**: Bit index manipulations using bitwise shifts (`>>`, `<<`) and bitwise AND (`&`).
* **Hardware Population Count**: Set-bit counting using CPU intrinsics (`BitOperations.PopCount`).

```csharp
var flags = new PackedBools64();

// Set individual bits
flags[0] = true;
flags[63] = true;

// Bit count
int setBits = flags.CountSetBits(); // 2

// Raw ulong value representation
ulong raw = flags.Value;
```

---

## 2. Fixed-Size Inline Arrays: `Flags128` & `Flags256`

Backed by C# 12 `[InlineArray(N)]` attributes over `PackedBools64` segments. These structures reside fully on the stack without any heap allocation or object overhead.

```csharp
// 256-bit bitset stored as a single contiguous stack value
var flags256 = new Flags256();

// Fast indexed access
flags256.Set(0, true);
flags256.Set(128, true);
flags256.Set(255, true);

// Bulk operations with C# 13 params ReadOnlySpan
flags256.SetBits([10, 20, 30, 40]);
flags256.ClearBits([10, 30]);

// Total active flags
int totalActive = flags256.CountSetBits();
```

---

## Performance Characteristics

| Structure | Size in Memory | Bit Capacity | Segment Type | PopCount Instruction |
| :--- | :---: | :---: | :--- | :--- |
| **`PackedBools8`** | 1 byte | 8 bits | `byte` | `POPCNT` |
| **`PackedBools16`** | 2 bytes | 16 bits | `ushort` | `POPCNT` |
| **`PackedBools32`** | 4 bytes | 32 bits | `uint` | `POPCNT` |
| **`PackedBools64`** | 8 bytes | 64 bits | `ulong` | `POPCNT` |
| **`Flags128`** | 16 bytes | 128 bits | `[InlineArray(2)] PackedBools64` | `2x POPCNT` |
| **`Flags256`** | 32 bytes | 256 bits | `[InlineArray(4)] PackedBools64` | `4x POPCNT` |
