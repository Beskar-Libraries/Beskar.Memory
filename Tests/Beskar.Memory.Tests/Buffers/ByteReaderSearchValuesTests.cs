using System;
using System.Buffers;
using System.Text;
using Xunit;
using Beskar.Memory.Buffers;
using Beskar.Memory.Tests.Utils;

namespace Beskar.Memory.Tests.Buffers;

public class ByteReaderSearchValuesTests
{
   private static readonly SearchValues<byte> Delimiters = SearchValues.Create([(byte)',', (byte)';', (byte)'\n', (byte)'\r']);

   [Fact]
   public void TryReadTo_SingleByteDelimiter_Span_Succeeds()
   {
      var data = "item1,item2,item3"u8.ToArray();
      var reader = new ByteReader(data);

      Assert.True(reader.TryReadTo(out var part1, (byte)','));
      Assert.Equal("item1", Encoding.UTF8.GetString(part1));

      Assert.True(reader.TryReadTo(out var part2, (byte)','));
      Assert.Equal("item2", Encoding.UTF8.GetString(part2));

      Assert.False(reader.TryReadTo(out var part3, (byte)','));
      Assert.Equal("item3", Encoding.UTF8.GetString(reader.ReadBytes(reader.BytesRemaining)));
   }

   [Fact]
   public void TryReadTo_MultiByteDelimiter_Span_Succeeds()
   {
      var data = "field1<SEP>field2<SEP>field3"u8.ToArray();
      var reader = new ByteReader(data);

      Assert.True(reader.TryReadTo(out var part1, "<SEP>"u8));
      Assert.Equal("field1", Encoding.UTF8.GetString(part1));

      Assert.True(reader.TryReadTo(out var part2, "<SEP>"u8));
      Assert.Equal("field2", Encoding.UTF8.GetString(part2));

      Assert.False(reader.TryReadTo(out _, "<SEP>"u8));
      Assert.Equal("field3", Encoding.UTF8.GetString(reader.ReadBytes(reader.BytesRemaining)));
   }

   [Fact]
   public void TryReadToAny_SearchValues_Span_CapturesMatchedDelimiter()
   {
      var data = "alpha,beta;gamma\ndelta"u8.ToArray();
      var reader = new ByteReader(data);

      Assert.True(reader.TryReadToAny(out var part1, Delimiters, out var d1));
      Assert.Equal("alpha", Encoding.UTF8.GetString(part1));
      Assert.Equal((byte)',', d1);

      Assert.True(reader.TryReadToAny(out var part2, Delimiters, out var d2));
      Assert.Equal("beta", Encoding.UTF8.GetString(part2));
      Assert.Equal((byte)';', d2);

      Assert.True(reader.TryReadToAny(out var part3, Delimiters, out var d3));
      Assert.Equal("gamma", Encoding.UTF8.GetString(part3));
      Assert.Equal((byte)'\n', d3);

      Assert.False(reader.TryReadToAny(out _, Delimiters));
      Assert.Equal("delta", Encoding.UTF8.GetString(reader.ReadBytes(reader.BytesRemaining)));
   }

   [Fact]
   public void IndexOf_IndexOfAny_Contains_Span()
   {
      var data = "hello world!"u8.ToArray();
      var reader = new ByteReader(data);

      Assert.Equal(5, reader.IndexOf((byte)' '));
      Assert.True(reader.Contains((byte)'w'));
      Assert.False(reader.Contains((byte)'z'));

      var search = SearchValues.Create([(byte)'x', (byte)'y', (byte)'!']);
      Assert.Equal(11, reader.IndexOfAny(search));
      Assert.True(reader.ContainsAny(search));
   }
}
