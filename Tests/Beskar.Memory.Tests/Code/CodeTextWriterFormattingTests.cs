using System;
using System.Globalization;
using Xunit;
using Beskar.Memory.Code;
using Beskar.Memory.Writers;

namespace Beskar.Memory.Tests.Code;

public class CodeTextWriterFormattingTests
{
   [Fact]
   public void CodeTextWriter_WriteFormatted_WritesValuesDirectly()
   {
      Span<char> buffer = stackalloc char[256];
      var writer = new CodeTextWriter(buffer);

      writer.WriteText("public const int Value = ");
      writer.WriteFormatted(42000);
      writer.WriteLine(";");

      var guid = Guid.Parse("11112222-3333-4444-5555-666677778888");
      writer.WriteText("public const string Id = \"");
      writer.WriteFormatted(guid, "D");
      writer.WriteLine("\";");

      var output = writer.ToString();
      Assert.Contains("public const int Value = 42000;", output);
      Assert.Contains("public const string Id = \"11112222-3333-4444-5555-666677778888\";", output);
   }

   [Fact]
   public void TextWriterIndentSlim_WriteFormatted_WritesValuesWithIndentation()
   {
      Span<char> buffer = stackalloc char[256];
      var writer = new TextWriterIndentSlim(buffer);

      writer.UpIndent();
      writer.WriteFormatted(100.5, "F1", CultureInfo.InvariantCulture);
      writer.WriteLine();

      var output = writer.ToString();
      Assert.Equal("   100.5\n", output);
   }
}
