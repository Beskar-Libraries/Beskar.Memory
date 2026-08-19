using System;
using System.Buffers;
using System.Buffers.Binary;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace Beskar.Memory.Buffers;

/// <summary>
/// A high-performance, stack-only <see langword="ref struct"/> reader designed for zero-allocation byte and binary deserialization.
/// Supports reading from a contiguous <see cref="ReadOnlySpan{byte}"/> or a fragmented <see cref="ReadOnlySequence{byte}"/>.
/// </summary>
[StructLayout(LayoutKind.Auto)]
[DebuggerDisplay("{DebuggerView, nq}")]
public ref struct ByteReader
{
   private readonly ReadOnlySpan<byte> _buffer;
   private SequenceReader<byte> _sequenceReader;

   private readonly bool _isSequence;
   private int _position;

   /// <summary>
   /// Gets the number of bytes remaining to be read.
   /// </summary>
   public readonly int BytesRemaining
   {
      [MethodImpl(MethodImplOptions.AggressiveInlining)]
      get => _isSequence ? (int)_sequenceReader.Remaining : _buffer.Length - _position;
   }

   /// <summary>
   /// Gets or sets the current reading position.
   /// </summary>
   public int Position
   {
      [MethodImpl(MethodImplOptions.AggressiveInlining)]
      readonly get => _isSequence ? (int)_sequenceReader.Consumed : _position;
      [MethodImpl(MethodImplOptions.AggressiveInlining)]
      set
      {
         if (_isSequence)
         {
            _sequenceReader = new SequenceReader<byte>(_sequenceReader.Sequence);
            _sequenceReader.Advance(value);
         }
         else
         {
            if (value < 0 || value > _buffer.Length)
            {
               throw new ArgumentOutOfRangeException(nameof(value));
            }
            _position = value;
         }
      }
   }

   /// <summary>
   /// Initializes a new instance of the <see cref="ByteReader"/> struct reading from a contiguous span.
   /// </summary>
   /// <param name="buffer">The backing byte span.</param>
   [MethodImpl(MethodImplOptions.AggressiveInlining)]
   public ByteReader(ReadOnlySpan<byte> buffer)
   {
      _buffer = buffer;
      _sequenceReader = default;
      _isSequence = false;
      _position = 0;
   }

   /// <summary>
   /// Initializes a new instance of the <see cref="ByteReader"/> struct reading from a fragmented sequence of spans.
   /// </summary>
   /// <param name="sequence">The backing read-only byte sequence.</param>
   [MethodImpl(MethodImplOptions.AggressiveInlining)]
   public ByteReader(ReadOnlySequence<byte> sequence)
   {
      _buffer = [];
      _sequenceReader = new SequenceReader<byte>(sequence);
      _isSequence = true;
      _position = 0;
   }

   /// <summary>
   /// Reads an unmanaged value in little-endian format from the buffer.
   /// </summary>
   /// <typeparam name="T">The type of unmanaged value to read.</typeparam>
   /// <returns>The unmanaged value read.</returns>
   [MethodImpl(MethodImplOptions.AggressiveInlining)]
   public T ReadLittleEndian<T>()
      where T : unmanaged
   {
      var size = Unsafe.SizeOf<T>();
      if (_isSequence)
      {
         if (_sequenceReader.UnreadSpan.Length >= size)
         {
            var span = _sequenceReader.UnreadSpan[..size];
            _sequenceReader.Advance(size);
            return InterpretLittleEndian<T>(span);
         }

         Span<byte> temp = stackalloc byte[size];
         if (!_sequenceReader.TryCopyTo(temp))
         {
            throw new ArgumentOutOfRangeException(nameof(size));
         }

         _sequenceReader.Advance(size);
         return InterpretLittleEndian<T>(temp);
      }
      else
      {
         var span = _buffer.Slice(_position, size);
         _position += size;
         return InterpretLittleEndian<T>(span);
      }
   }

   [MethodImpl(MethodImplOptions.AggressiveInlining)]
   private static T InterpretLittleEndian<T>(ReadOnlySpan<byte> span)
      where T : unmanaged
   {
      var size = Unsafe.SizeOf<T>();
      if (!BitConverter.IsLittleEndian)
      {
         switch (size)
         {
            case 1:
               break;
            case 2:
            {
               var val = Unsafe.ReadUnaligned<ushort>(ref MemoryMarshal.GetReference(span));
               var rev = BinaryPrimitives.ReverseEndianness(val);
               return Unsafe.As<ushort, T>(ref rev);
            }
            case 4:
            {
               var val = Unsafe.ReadUnaligned<uint>(ref MemoryMarshal.GetReference(span));
               var rev = BinaryPrimitives.ReverseEndianness(val);
               return Unsafe.As<uint, T>(ref rev);
            }
            case 8:
            {
               var val = Unsafe.ReadUnaligned<ulong>(ref MemoryMarshal.GetReference(span));
               var rev = BinaryPrimitives.ReverseEndianness(val);
               return Unsafe.As<ulong, T>(ref rev);
            }
            default:
            {
               Span<byte> revTemp = stackalloc byte[size];
               span.CopyTo(revTemp);
               revTemp.Reverse();
               return Unsafe.ReadUnaligned<T>(ref MemoryMarshal.GetReference(revTemp));
            }
         }
      }

      return Unsafe.ReadUnaligned<T>(ref MemoryMarshal.GetReference(span));
   }

   /// <summary>
   /// Reads an unmanaged value in big-endian format from the buffer.
   /// </summary>
   /// <typeparam name="T">The type of unmanaged value to read.</typeparam>
   /// <returns>The unmanaged value read.</returns>
   [MethodImpl(MethodImplOptions.AggressiveInlining)]
   public T ReadBigEndian<T>()
      where T : unmanaged
   {
      var size = Unsafe.SizeOf<T>();
      if (_isSequence)
      {
         if (_sequenceReader.UnreadSpan.Length >= size)
         {
            var span = _sequenceReader.UnreadSpan[..size];
            _sequenceReader.Advance(size);

            return InterpretBigEndian<T>(span);
         }

         Span<byte> temp = stackalloc byte[size];
         if (!_sequenceReader.TryCopyTo(temp))
         {
            throw new ArgumentOutOfRangeException(nameof(size));
         }
         _sequenceReader.Advance(size);
         return InterpretBigEndian<T>(temp);
      }

      var spanTwo = _buffer.Slice(_position, size);
      _position += size;

      return InterpretBigEndian<T>(spanTwo);
   }

   [MethodImpl(MethodImplOptions.AggressiveInlining)]
   private static T InterpretBigEndian<T>(ReadOnlySpan<byte> span)
      where T : unmanaged
   {
      var size = Unsafe.SizeOf<T>();
      if (!BitConverter.IsLittleEndian)
         return Unsafe.ReadUnaligned<T>(ref MemoryMarshal.GetReference(span));

      switch (size)
      {
         case 1:
            break;
         case 2:
         {
            var val = Unsafe.ReadUnaligned<ushort>(ref MemoryMarshal.GetReference(span));
            var rev = BinaryPrimitives.ReverseEndianness(val);
            return Unsafe.As<ushort, T>(ref rev);
         }
         case 4:
         {
            var val = Unsafe.ReadUnaligned<uint>(ref MemoryMarshal.GetReference(span));
            var rev = BinaryPrimitives.ReverseEndianness(val);
            return Unsafe.As<uint, T>(ref rev);
         }
         case 8:
         {
            var val = Unsafe.ReadUnaligned<ulong>(ref MemoryMarshal.GetReference(span));
            var rev = BinaryPrimitives.ReverseEndianness(val);
            return Unsafe.As<ulong, T>(ref rev);
         }
         default:
         {
            Span<byte> revTemp = stackalloc byte[size];
            span.CopyTo(revTemp);
            revTemp.Reverse();
            return Unsafe.ReadUnaligned<T>(ref MemoryMarshal.GetReference(revTemp));
         }
      }

      return Unsafe.ReadUnaligned<T>(ref MemoryMarshal.GetReference(span));
   }

   /// <summary>
   /// Reads a string raw without any encoding (memory recast/byte copy) to a new heap-allocated string.
   /// </summary>
   /// <param name="size">The size in bytes to read.</param>
   /// <returns>The string read.</returns>
   [MethodImpl(MethodImplOptions.AggressiveInlining)]
   public string ReadStringRawToString(int size)
   {
      var chars = ReadStringRaw(size);
      return new string(chars);
   }

   /// <summary>
   /// Reads a string raw without any encoding (memory recast/byte copy) directly as a character span.
   /// </summary>
   /// <param name="size">The size in bytes to read.</param>
   /// <returns>The read character span.</returns>
   [MethodImpl(MethodImplOptions.AggressiveInlining)]
   public ReadOnlySpan<char> ReadStringRaw(int size)
   {
      if (size == 0)
      {
         return [];
      }

      var raw = ReadBytes(size);
      var chars = MemoryMarshal.Cast<byte, char>(raw);

      return chars;
   }

   /// <summary>
   /// Reads a string of the specified size in bytes using custom encoding.
   /// </summary>
   /// <param name="size">The size in bytes to read.</param>
   /// <param name="encoding">The encoding to use.</param>
   /// <returns>The string read.</returns>
   [MethodImpl(MethodImplOptions.AggressiveInlining)]
   public string ReadString(int size, Encoding encoding)
   {
      if (_isSequence)
      {
         if (_sequenceReader.UnreadSpan.Length >= size)
         {
            var raw = _sequenceReader.UnreadSpan[..size];
            _sequenceReader.Advance(size);

            return encoding.GetString(raw);
         }

         var rented = ArrayPool<byte>.Shared.Rent(size);
         try
         {
            if (!_sequenceReader.TryCopyTo(rented.AsSpan(0, size)))
            {
               throw new ArgumentOutOfRangeException(nameof(size));
            }
            _sequenceReader.Advance(size);
            return encoding.GetString(rented, 0, size);
         }
         finally
         {
            ArrayPool<byte>.Shared.Return(rented);
         }
      }

      var result = _buffer.Slice(_position, size);
      _position += size;

      return encoding.GetString(result);
   }

   /// <summary>
   /// Reads bytes directly into the provided destination span.
   /// </summary>
   [MethodImpl(MethodImplOptions.AggressiveInlining)]
   public void ReadBytes(Span<byte> destination)
   {
      var length = destination.Length;
      if (_isSequence)
      {
         if (_sequenceReader.UnreadSpan.Length >= length)
         {
            _sequenceReader.UnreadSpan[..length].CopyTo(destination);
            _sequenceReader.Advance(length);
            return;
         }

         if (!_sequenceReader.TryCopyTo(destination))
         {
            throw new ArgumentOutOfRangeException(nameof(destination));
         }
         _sequenceReader.Advance(length);
      }
      else
      {
         _buffer.Slice(_position, length).CopyTo(destination);
         _position += length;
      }
   }

   /// <summary>
   /// Reads a span of bytes of the specified length.
   /// </summary>
   /// <param name="length">The number of bytes to read.</param>
   /// <returns>The read span of bytes.</returns>
   [MethodImpl(MethodImplOptions.AggressiveInlining)]
   public ReadOnlySpan<byte> ReadBytes(int length)
   {
      if (_isSequence)
      {
         if (_sequenceReader.UnreadSpan.Length >= length)
         {
            var span = _sequenceReader.UnreadSpan[..length];
            _sequenceReader.Advance(length);
            return span;
         }

         var arr = new byte[length];
         if (!_sequenceReader.TryCopyTo(arr))
         {
            throw new ArgumentOutOfRangeException(nameof(length));
         }
         _sequenceReader.Advance(length);
         return arr;
      }

      var result = _buffer.Slice(_position, length);
      _position += length;

      return result;
   }

   /// <summary>
   /// Reads a single byte.
   /// </summary>
   [MethodImpl(MethodImplOptions.AggressiveInlining)]
   public byte ReadByte()
   {
      if (_isSequence)
      {
         if (!_sequenceReader.TryRead(out var value))
         {
            throw new InvalidOperationException("End of sequence reached.");
         }

         return value;
      }

      var result = _buffer[_position];
      _position++;

      return result;
   }

   /// <summary>
   /// Attempts to read data up to the specified delimiter byte.
   /// </summary>
   /// <param name="span">When this method returns, the read-only span containing the read data.</param>
   /// <param name="delimiter">The delimiter byte to search for.</param>
   /// <param name="advancePastDelimiter"><see langword="true"/> to advance past the delimiter; otherwise, <see langword="false"/>.</param>
   /// <returns><see langword="true"/> if the delimiter was found; otherwise, <see langword="false"/>.</returns>
   [MethodImpl(MethodImplOptions.AggressiveInlining)]
   public bool TryReadTo(out ReadOnlySpan<byte> span, byte delimiter, bool advancePastDelimiter = true)
   {
      if (_isSequence)
      {
         if (_sequenceReader.TryReadTo(out ReadOnlySequence<byte> seq, delimiter, advancePastDelimiter))
         {
            span = seq.IsSingleSegment ? seq.FirstSpan : seq.ToArray();
            return true;
         }

         span = default;
         return false;
      }

      var unread = _buffer[_position..];
      var index = unread.IndexOf(delimiter);
      if (index < 0)
      {
         span = default;
         return false;
      }

      span = unread[..index];
      _position += index + (advancePastDelimiter ? 1 : 0);
      return true;
   }

   /// <summary>
   /// Attempts to read data up to the specified multi-byte delimiter.
   /// </summary>
   /// <param name="span">When this method returns, the read-only span containing the read data.</param>
   /// <param name="delimiter">The delimiter span to search for.</param>
   /// <param name="advancePastDelimiter"><see langword="true"/> to advance past the delimiter; otherwise, <see langword="false"/>.</param>
   /// <returns><see langword="true"/> if the delimiter was found; otherwise, <see langword="false"/>.</returns>
   [MethodImpl(MethodImplOptions.AggressiveInlining)]
   public bool TryReadTo(out ReadOnlySpan<byte> span, ReadOnlySpan<byte> delimiter, bool advancePastDelimiter = true)
   {
      if (_isSequence)
      {
         if (_sequenceReader.TryReadTo(out ReadOnlySequence<byte> seq, delimiter, advancePastDelimiter))
         {
            span = seq.IsSingleSegment ? seq.FirstSpan : seq.ToArray();
            return true;
         }

         span = default;
         return false;
      }

      var unread = _buffer[_position..];
      var index = unread.IndexOf(delimiter);
      if (index < 0)
      {
         span = default;
         return false;
      }

      span = unread[..index];
      _position += index + (advancePastDelimiter ? delimiter.Length : 0);
      return true;
   }

   /// <summary>
   /// Attempts to read data up to any byte matching the SIMD-accelerated <see cref="SearchValues{Byte}"/>.
   /// </summary>
   /// <param name="span">When this method returns, the read-only span containing the read data.</param>
   /// <param name="searchValues">The vectorized search values.</param>
   /// <param name="advancePastDelimiter"><see langword="true"/> to advance past the delimiter; otherwise, <see langword="false"/>.</param>
   /// <returns><see langword="true"/> if a matching byte was found; otherwise, <see langword="false"/>.</returns>
   [MethodImpl(MethodImplOptions.AggressiveInlining)]
   public bool TryReadToAny(out ReadOnlySpan<byte> span, SearchValues<byte> searchValues, bool advancePastDelimiter = true)
   {
      return TryReadToAny(out span, searchValues, out _, advancePastDelimiter);
   }

   /// <summary>
   /// Attempts to read data up to any byte matching the SIMD-accelerated <see cref="SearchValues{Byte}"/>, capturing the matched delimiter byte.
   /// </summary>
   /// <param name="span">When this method returns, the read-only span containing the read data.</param>
   /// <param name="searchValues">The vectorized search values.</param>
   /// <param name="matchedDelimiter">When this method returns, the delimiter byte that matched.</param>
   /// <param name="advancePastDelimiter"><see langword="true"/> to advance past the delimiter; otherwise, <see langword="false"/>.</param>
   /// <returns><see langword="true"/> if a matching byte was found; otherwise, <see langword="false"/>.</returns>
   [MethodImpl(MethodImplOptions.AggressiveInlining)]
   public bool TryReadToAny(
      out ReadOnlySpan<byte> span,
      SearchValues<byte> searchValues,
      out byte matchedDelimiter,
      bool advancePastDelimiter = true)
   {
      ArgumentNullException.ThrowIfNull(searchValues);

      if (_isSequence)
      {
         var unreadSpan = _sequenceReader.UnreadSpan;
         var idx = unreadSpan.IndexOfAny(searchValues);
         if (idx >= 0)
         {
            matchedDelimiter = unreadSpan[idx];
            span = unreadSpan[..idx];
            _sequenceReader.Advance(idx + (advancePastDelimiter ? 1 : 0));
            return true;
         }

         var totalConsumed = 0;
         var seqReaderCopy = _sequenceReader;
         while (!seqReaderCopy.End)
         {
            var curSpan = seqReaderCopy.UnreadSpan;
            var pos = curSpan.IndexOfAny(searchValues);
            if (pos >= 0)
            {
               matchedDelimiter = curSpan[pos];
               var totalLen = totalConsumed + pos;
               var arr = new byte[totalLen];
               _sequenceReader.TryCopyTo(arr);
               _sequenceReader.Advance(totalLen + (advancePastDelimiter ? 1 : 0));
               span = arr;
               return true;
            }

            totalConsumed += curSpan.Length;
            seqReaderCopy.Advance(curSpan.Length);
         }

         span = default;
         matchedDelimiter = 0;
         return false;
      }

      var unread = _buffer[_position..];
      var index = unread.IndexOfAny(searchValues);
      if (index < 0)
      {
         span = default;
         matchedDelimiter = 0;
         return false;
      }

      matchedDelimiter = unread[index];
      span = unread[..index];
      _position += index + (advancePastDelimiter ? 1 : 0);
      return true;
   }

   /// <summary>
   /// Reads data up to the specified delimiter byte, throwing if the delimiter is not found.
   /// </summary>
   /// <param name="delimiter">The delimiter byte to search for.</param>
   /// <param name="advancePastDelimiter"><see langword="true"/> to advance past the delimiter; otherwise, <see langword="false"/>.</param>
   /// <returns>The read-only span containing the read data.</returns>
   /// <exception cref="InvalidOperationException">Thrown if the delimiter is not found.</exception>
   [MethodImpl(MethodImplOptions.AggressiveInlining)]
   public ReadOnlySpan<byte> ReadTo(byte delimiter, bool advancePastDelimiter = true)
   {
      if (!TryReadTo(out var span, delimiter, advancePastDelimiter))
      {
         throw new InvalidOperationException($"Delimiter '{delimiter}' not found in buffer.");
      }

      return span;
   }

   /// <summary>
   /// Reads data up to any byte matching the specified SIMD-accelerated search values, throwing if not found.
   /// </summary>
   /// <param name="searchValues">The vectorized search values.</param>
   /// <param name="advancePastDelimiter"><see langword="true"/> to advance past the delimiter; otherwise, <see langword="false"/>.</param>
   /// <returns>The read-only span containing the read data.</returns>
   /// <exception cref="InvalidOperationException">Thrown if none of the search values are found.</exception>
   [MethodImpl(MethodImplOptions.AggressiveInlining)]
   public ReadOnlySpan<byte> ReadToAny(SearchValues<byte> searchValues, bool advancePastDelimiter = true)
   {
      if (!TryReadToAny(out var span, searchValues, advancePastDelimiter))
      {
         throw new InvalidOperationException("None of the search values were found in buffer.");
      }

      return span;
   }

   /// <summary>
   /// Returns the relative index of the first occurrence of the specified byte value in the unread buffer.
   /// </summary>
   /// <param name="value">The byte value to find.</param>
   /// <returns>The 0-based relative index, or -1 if not found.</returns>
   [MethodImpl(MethodImplOptions.AggressiveInlining)]
   public readonly int IndexOf(byte value)
   {
      return _isSequence
         ? _sequenceReader.UnreadSpan.IndexOf(value)
         : _buffer[_position..].IndexOf(value);
   }

   /// <summary>
   /// Returns the relative index of the first occurrence of any matching byte in the unread buffer using SIMD acceleration.
   /// </summary>
   /// <param name="searchValues">The vectorized search values.</param>
   /// <returns>The 0-based relative index, or -1 if not found.</returns>
   [MethodImpl(MethodImplOptions.AggressiveInlining)]
   public readonly int IndexOfAny(SearchValues<byte> searchValues)
   {
      ArgumentNullException.ThrowIfNull(searchValues);
      return _isSequence
         ? _sequenceReader.UnreadSpan.IndexOfAny(searchValues)
         : _buffer[_position..].IndexOfAny(searchValues);
   }

   /// <summary>
   /// Returns the relative index of the first occurrence of the specified byte sequence in the unread buffer.
   /// </summary>
   /// <param name="value">The byte sequence to find.</param>
   /// <returns>The 0-based relative index, or -1 if not found.</returns>
   [MethodImpl(MethodImplOptions.AggressiveInlining)]
   public readonly int IndexOf(ReadOnlySpan<byte> value)
   {
      return _isSequence
         ? _sequenceReader.UnreadSpan.IndexOf(value)
         : _buffer[_position..].IndexOf(value);
   }

   /// <summary>
   /// Determines whether the unread buffer contains the specified byte value.
   /// </summary>
   /// <param name="value">The byte value to locate.</param>
   /// <returns><see langword="true"/> if found; otherwise, <see langword="false"/>.</returns>
   [MethodImpl(MethodImplOptions.AggressiveInlining)]
   public readonly bool Contains(byte value) => IndexOf(value) >= 0;

   /// <summary>
   /// Determines whether the unread buffer contains any of the bytes matching the specified SIMD-accelerated search values.
   /// </summary>
   /// <param name="searchValues">The vectorized search values.</param>
   /// <returns><see langword="true"/> if found; otherwise, <see langword="false"/>.</returns>
   [MethodImpl(MethodImplOptions.AggressiveInlining)]
   public readonly bool ContainsAny(SearchValues<byte> searchValues) => IndexOfAny(searchValues) >= 0;

   private readonly string DebuggerView => _isSequence
      ? $"ByteReader[SeqConsumed={_sequenceReader.Consumed}/SeqRem={_sequenceReader.Remaining}]"
      : $"ByteReader[Pos={_position}/Cap={_buffer.Length}]";
}
