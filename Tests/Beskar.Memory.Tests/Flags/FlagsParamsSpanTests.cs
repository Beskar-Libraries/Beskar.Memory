using System;
using Xunit;
using Beskar.Memory.Flags;

namespace Beskar.Memory.Tests.Flags;

public class FlagsParamsSpanTests
{
   [Fact]
   public void Flags128_SetRawValues_And_SetBits_ClearBits()
   {
      var flags = new Flags128();

      flags.SetRawValues([0x1UL, 0x2UL]);
      Assert.True(flags.Get(0));
      Assert.True(flags.Get(65));
      Assert.False(flags.Get(1));

      flags.SetBits([10, 20, 30]);
      Assert.True(flags.Get(10));
      Assert.True(flags.Get(20));
      Assert.True(flags.Get(30));

      flags.ClearBits([10, 30]);
      Assert.False(flags.Get(10));
      Assert.True(flags.Get(20));
      Assert.False(flags.Get(30));
   }

   [Fact]
   public void Flags256_SetRawValues_And_SetBits_ClearBits()
   {
      var flags = new Flags256();

      flags.SetRawValues([0x1UL, 0x2UL, 0x4UL, 0x8UL]);
      Assert.True(flags.Get(0));
      Assert.True(flags.Get(65));
      Assert.True(flags.Get(130));
      Assert.True(flags.Get(195));

      flags.SetBits([5, 105, 205]);
      Assert.True(flags.Get(5));
      Assert.True(flags.Get(105));
      Assert.True(flags.Get(205));

      flags.ClearBits([5, 205]);
      Assert.False(flags.Get(5));
      Assert.True(flags.Get(105));
      Assert.False(flags.Get(205));
   }
}
