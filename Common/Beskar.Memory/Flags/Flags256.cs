using System;
using System.Runtime.CompilerServices;

namespace Beskar.Memory.Flags;

/// <summary>
/// A high-performance, 256-bit bitset implemented as an inline array of four <see cref="PackedBools64"/> segments.
/// </summary>
[InlineArray(4)]
public struct Flags256 : IEquatable<Flags256>
{
   private PackedBools64 _element;

   /// <summary>
   /// Gets the boolean value of the bit at the specified index.
   /// </summary>
   /// <param name="bitIndex">The 0-based bit index (0-255).</param>
   [MethodImpl(MethodImplOptions.AggressiveInlining)]
   public readonly bool Get(int bitIndex)
   {
      if ((uint)bitIndex >= 256)
      {
         throw new ArgumentOutOfRangeException(nameof(bitIndex));
      }

      return this[bitIndex >> 6][bitIndex & 63];
   }

   /// <summary>
   /// Sets the boolean value of the bit at the specified index.
   /// </summary>
   /// <param name="bitIndex">The 0-based bit index (0-255).</param>
   /// <param name="value">The boolean value to set.</param>
   [MethodImpl(MethodImplOptions.AggressiveInlining)]
   public void Set(int bitIndex, bool value)
   {
      if ((uint)bitIndex >= 256)
      {
         throw new ArgumentOutOfRangeException(nameof(bitIndex));
      }

      ref var element = ref this[bitIndex >> 6];
      element[bitIndex & 63] = value;
   }

   /// <summary>
   /// Counts the total number of set (true) bits.
   /// </summary>
   [MethodImpl(MethodImplOptions.AggressiveInlining)]
   public readonly int CountSetBits()
   {
      return this[0].CountSetBits() +
             this[1].CountSetBits() +
             this[2].CountSetBits() +
             this[3].CountSetBits();
   }

   /// <summary>
   /// Sets the raw 64-bit values for all four segments.
   /// </summary>
   [MethodImpl(MethodImplOptions.AggressiveInlining)]
   public void SetRawValues(ulong v0, ulong v1, ulong v2, ulong v3)
   {
      this[0] = new PackedBools64(v0);
      this[1] = new PackedBools64(v1);
      this[2] = new PackedBools64(v2);
      this[3] = new PackedBools64(v3);
   }

   /// <summary>
   /// Sets the raw 64-bit values from the specified span.
   /// </summary>
   /// <param name="values">The raw 64-bit values to set.</param>
   [MethodImpl(MethodImplOptions.AggressiveInlining)]
   public void SetRawValues(params ReadOnlySpan<ulong> values)
   {
      if (values.Length > 0) this[0] = new PackedBools64(values[0]);
      if (values.Length > 1) this[1] = new PackedBools64(values[1]);
      if (values.Length > 2) this[2] = new PackedBools64(values[2]);
      if (values.Length > 3) this[3] = new PackedBools64(values[3]);
   }

   /// <summary>
   /// Sets multiple bits to true in the bitset.
   /// </summary>
   /// <param name="bitIndices">The bit indices to set to true.</param>
   [MethodImpl(MethodImplOptions.AggressiveInlining)]
   public void SetBits(params ReadOnlySpan<int> bitIndices)
   {
      for (var i = 0; i < bitIndices.Length; i++)
      {
         Set(bitIndices[i], true);
      }
   }

   /// <summary>
   /// Clears multiple bits (sets to false) in the bitset.
   /// </summary>
   /// <param name="bitIndices">The bit indices to clear.</param>
   [MethodImpl(MethodImplOptions.AggressiveInlining)]
   public void ClearBits(params ReadOnlySpan<int> bitIndices)
   {
      for (var i = 0; i < bitIndices.Length; i++)
      {
         Set(bitIndices[i], false);
      }
   }

   /// <inheritdoc />
   [MethodImpl(MethodImplOptions.AggressiveInlining)]
   public readonly bool Equals(Flags256 other)
   {
      return this[0] == other[0] &&
             this[1] == other[1] &&
             this[2] == other[2] &&
             this[3] == other[3];
   }

   /// <inheritdoc />
   public readonly override bool Equals(object? obj)
   {
      return obj is Flags256 other && Equals(other);
   }

   /// <inheritdoc />
   public readonly override int GetHashCode()
   {
      return HashCode.Combine(this[0], this[1], this[2], this[3]);
   }

   /// <summary>
   /// Compares two instances for equality.
   /// </summary>
   public static bool operator ==(Flags256 left, Flags256 right)
   {
      return left.Equals(right);
   }

   /// <summary>
   /// Compares two instances for inequality.
   /// </summary>
   public static bool operator !=(Flags256 left, Flags256 right)
   {
      return !left.Equals(right);
   }
}
