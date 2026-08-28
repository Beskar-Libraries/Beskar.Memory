extern alias Generator;

using Beskar.Memory.Code.NoPrimitiveGenerator.Attributes;
using Beskar.Memory.Code.NoPrimitiveGenerator.Tests.Constants;
using Beskar.Memory.Tests.Utils;
using Microsoft.CodeAnalysis;
using System.Linq;
using Xunit;

namespace Beskar.Memory.Code.NoPrimitiveGenerator.Tests.Common;

public sealed class NoPrimitiveTests
{
   [Fact]
   public void ScenarioCompilesWithoutDiagnostics()
   {
      var result = Compilations.Create()
         .AddTestScenario("Scenarios/Simple")
         .WithReferenceByType<NoPrimitiveAttribute>()
         .AddSourceGenerator(new Generator::Beskar.Memory.Code.NoPrimitiveGenerator.Generator.NoPrimitiveGenerator())
         .Create();

      Assert.Empty(result.Diagnostics);
      Assert.Empty(result.GeneratedDiagnostics);
   }

   [Fact]
   public void SByteGeneratesNegativeAndPositiveValues()
   {
      var source = """
         using Beskar.Memory.Code.NoPrimitiveGenerator.Attributes;

         namespace TestNamespace;

         [NoPrimitive]
         public enum SignedSmall : sbyte
         {
            None = 0
         }
         """;

      var result = Compilations.Create()
         .AddSourceText(source)
         .WithReferenceByType<NoPrimitiveAttribute>()
         .AddSourceGenerator(new Generator::Beskar.Memory.Code.NoPrimitiveGenerator.Generator.NoPrimitiveGenerator())
         .Create();

      Assert.Empty(result.Diagnostics);
      Assert.Empty(result.GeneratedDiagnostics);

      var generatedTree = result.GeneratedSyntaxTrees.FirstOrDefault(t => t.FilePath.Contains("SignedSmallGenerated"));
      Assert.NotNull(generatedTree);

      var text = generatedTree.ToString();
      Assert.Contains("enum SignedSmallGenerated : sbyte", text);
      Assert.Contains("ValueMinus128 = -128,", text);
      Assert.Contains("ValueMinus1 = -1,", text);
      Assert.Contains("Value0 = 0,", text);
      Assert.Contains("Value1 = 1,", text);
      Assert.Contains("Value127 = 127,", text);
   }

   [Fact]
   public void ByteGeneratesFullUnsignedRange()
   {
      var source = """
         using Beskar.Memory.Code.NoPrimitiveGenerator.Attributes;

         namespace TestNamespace;

         [NoPrimitive]
         public enum UnsignedSmall : byte
         {
            None = 0
         }
         """;

      var result = Compilations.Create()
         .AddSourceText(source)
         .WithReferenceByType<NoPrimitiveAttribute>()
         .AddSourceGenerator(new Generator::Beskar.Memory.Code.NoPrimitiveGenerator.Generator.NoPrimitiveGenerator())
         .Create();

      Assert.Empty(result.Diagnostics);
      Assert.Empty(result.GeneratedDiagnostics);

      var generatedTree = result.GeneratedSyntaxTrees.FirstOrDefault(t => t.FilePath.Contains("UnsignedSmallGenerated"));
      Assert.NotNull(generatedTree);

      var text = generatedTree.ToString();
      Assert.Contains("enum UnsignedSmallGenerated : byte", text);
      Assert.Contains("Value0 = 0,", text);
      Assert.Contains("Value255 = 255,", text);
      Assert.DoesNotContain("Minus", text);
   }

   [Fact]
   public void CustomNameAndPrefixAppliedCorrectly()
   {
      var source = """
         using Beskar.Memory.Code.NoPrimitiveGenerator.Attributes;

         namespace TestNamespace;

         [NoPrimitive(GeneratedName = "MyCustomByteEnum", ValuePrefix = "Field")]
         public enum OriginalEnum : byte
         {
            None = 0
         }
         """;

      var result = Compilations.Create()
         .AddSourceText(source)
         .WithReferenceByType<NoPrimitiveAttribute>()
         .AddSourceGenerator(new Generator::Beskar.Memory.Code.NoPrimitiveGenerator.Generator.NoPrimitiveGenerator())
         .Create();

      Assert.Empty(result.Diagnostics);
      Assert.Empty(result.GeneratedDiagnostics);

      var generatedTree = result.GeneratedSyntaxTrees.FirstOrDefault(t => t.FilePath.Contains("MyCustomByteEnum"));
      Assert.NotNull(generatedTree);

      var text = generatedTree.ToString();
      Assert.Contains("enum MyCustomByteEnum : byte", text);
      Assert.Contains("Field0 = 0,", text);
      Assert.Contains("Field255 = 255,", text);
   }

   [Fact]
   public void UnsupportedUnderlyingTypeEmitsDiagnostic()
   {
      var source = """
         using Beskar.Memory.Code.NoPrimitiveGenerator.Attributes;

         namespace TestNamespace;

         [NoPrimitive]
         public enum LargeEnum : int
         {
            None = 0
         }
         """;

      var result = Compilations.Create()
         .AddSourceText(source)
         .WithReferenceByType<NoPrimitiveAttribute>()
         .AddSourceGenerator(new Generator::Beskar.Memory.Code.NoPrimitiveGenerator.Generator.NoPrimitiveGenerator())
         .Create();

      var diagnostic = Assert.Single(result.GeneratedDiagnostics);
      Assert.Equal("NP002", diagnostic.Id);
   }
}
