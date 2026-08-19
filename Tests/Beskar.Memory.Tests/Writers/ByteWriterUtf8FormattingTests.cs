using System;
using System.Text;
using Xunit;
using Beskar.Memory.Extensions;
using Beskar.Memory.Writers;

namespace Beskar.Memory.Tests.Writers;

public class ByteWriterUtf8FormattingTests
{
   [Fact]
   public void WriteFormatted_NumbersAndGuids_FormatsCorrectly()
   {
      Span<byte> buffer = stackalloc byte[128];
      var writer = new ByteWriter(buffer);

      var writtenInt = writer.WriteFormatted(12345);
      Assert.Equal(5, writtenInt);

      var separator = writer.WriteStringRaw(":");

      var guid = Guid.Parse("d3b07384-d113-4679-b1d6-11f8101a88b5");
      var writtenGuid = writer.WriteFormatted(guid, "D");
      Assert.Equal(36, writtenGuid);

      var resultString = Encoding.UTF8.GetString(writer.WrittenSpan);
      Assert.Equal("12345:d3b07384-d113-4679-b1d6-11f8101a88b5", resultString);
   }

   [Fact]
   public void WriteBytes_ParamsOverload_ZeroAllocationAtCallSite()
   {
      Span<byte> buffer = stackalloc byte[64];
      var writer = new ByteWriter(buffer);

      // Using params overload with inline arguments
      writer.WriteBytes([1, 2, 3, 4]);
      writer.Write([5, 6, 7]);

      Assert.Equal([1, 2, 3, 4, 5, 6, 7], writer.WrittenSpan.ToArray());
   }

   [Fact]
   public void TryFormatUtf8_ExtensionMethod_WritesToSpan()
   {
      Span<byte> dest = stackalloc byte[32];
      var date = new DateOnly(2026, 8, 19);

      Assert.True(date.TryFormatUtf8(dest, out var written, "yyyy-MM-dd"));
      var formatted = Encoding.UTF8.GetString(dest[..written]);
      Assert.Equal("2026-08-19", formatted);
   }
}
