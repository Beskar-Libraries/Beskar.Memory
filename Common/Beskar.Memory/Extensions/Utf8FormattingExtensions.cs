using System;
using System.Buffers;
using System.Runtime.CompilerServices;
using Beskar.Memory.Owners;

namespace Beskar.Memory.Extensions;

/// <summary>
/// Provides zero-allocation UTF-8 formatting extensions for types implementing <see cref="IUtf8SpanFormattable"/>.
/// </summary>
public static class Utf8FormattingExtensions
{
   /// <summary>
   /// Attempts to format a value implementing <see cref="IUtf8SpanFormattable"/> into the specified byte span.
   /// </summary>
   /// <typeparam name="T">The type implementing <see cref="IUtf8SpanFormattable"/>.</typeparam>
   /// <param name="value">The formattable value.</param>
   /// <param name="destination">The destination byte span.</param>
   /// <param name="bytesWritten">When this method returns, the number of bytes written to the span.</param>
   /// <param name="format">The optional format span.</param>
   /// <param name="provider">The optional format provider.</param>
   /// <returns><see langword="true"/> if the formatting was successful; otherwise, <see langword="false"/>.</returns>
   [MethodImpl(MethodImplOptions.AggressiveInlining)]
   public static bool TryFormatUtf8<T>(
      this T value,
      Span<byte> destination,
      out int bytesWritten,
      ReadOnlySpan<char> format = default,
      IFormatProvider? provider = null)
      where T : IUtf8SpanFormattable
   {
      return value.TryFormat(destination, out bytesWritten, format, provider);
   }
}
