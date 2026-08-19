using System;
using Xunit;
using Beskar.Memory.Buffers;
using Beskar.Memory.Delegates;

namespace Beskar.Memory.Tests.Buffers;

public class TwoSpanRefStructTests
{
   private ref struct CustomRefStruct(int id)
   {
      public int Id = id;
   }

   [Fact]
   public void TwoSpan_IndexingAndEnumeration_WorksCorrectly()
   {
      Span<int> first = [1, 2];
      Span<int> second = [3, 4];

      var twoSpan = new TwoSpan<int>(first, second);
      Assert.Equal(4, twoSpan.Length);
      Assert.Equal(1, twoSpan[0]);
      Assert.Equal(2, twoSpan[1]);
      Assert.Equal(3, twoSpan[2]);
      Assert.Equal(4, twoSpan[3]);

      var count = 0;
      foreach (ref var item in twoSpan)
      {
         count += item;
      }
      Assert.Equal(10, count);

      var array = twoSpan.ToArray();
      Assert.Equal([1, 2, 3, 4], array);
   }

   [Fact]
   public void SpanDelegates_WithRefStructs_ExecutesCleanly()
   {
      RefAction<CustomRefStruct> increment = (ref CustomRefStruct val) => val.Id += 10;
      var item = new CustomRefStruct(5);
      increment(ref item);
      Assert.Equal(15, item.Id);

      ReadOnlySpanAction<int, CustomRefStruct> action = (span, state) =>
      {
         var sum = 0;
         foreach (var v in span) sum += v;
         Assert.Equal(6, sum);
         Assert.Equal(15, state.Id);
      };

      ReadOnlySpan<int> numbers = [1, 2, 3];
      action(numbers, item);
   }
}
