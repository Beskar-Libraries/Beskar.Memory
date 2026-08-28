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
   public void SByteGeneratesNegativeAndPositiveValuesWithMath()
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
      Assert.Contains("static partial class SignedSmallGeneratedExtensions", text);
      Assert.Contains("public SignedSmallGenerated Negate()", text);
      Assert.Contains("public SignedSmallGenerated Abs()", text);
      Assert.Contains("public SignedSmallGenerated Add(SignedSmallGenerated other)", text);
      Assert.Contains("public static SignedSmallGenerated operator +(SignedSmallGenerated left, SignedSmallGenerated right)", text);
      Assert.Contains("public static SignedSmallGenerated operator -(SignedSmallGenerated operand)", text);
   }

   [Fact]
   public void ByteGeneratesFullUnsignedRangeAndMath()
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
      Assert.Contains("static partial class UnsignedSmallGeneratedExtensions", text);
      Assert.Contains("public byte ToPrimitive()", text);
      Assert.Contains("public UnsignedSmallGenerated Next()", text);
      Assert.Contains("public UnsignedSmallGenerated Previous()", text);
      Assert.Contains("public static UnsignedSmallGenerated operator +(UnsignedSmallGenerated left, UnsignedSmallGenerated right)", text);
   }

   [Fact]
   public void OperatorOverloadsWorkInGeneratedCode()
   {
      var source = """
         using Beskar.Memory.Code.NoPrimitiveGenerator.Attributes;

         namespace TestNamespace;

         [NoPrimitive(GeneratedName = "ByteEnum")]
         public enum InputEnum : byte
         {
            None = 0
         }

         public static class Consumer
         {
            public static ByteEnum TestOperations(ByteEnum a, ByteEnum b)
            {
               var sum = a + b;
               var diff = a - b;
               var prod = a * (byte)2;
               var div = a / b;
               var mod = a % b;
               sum++;
               diff--;
               return sum + diff + prod + div + mod;
            }
         }
         """;

      var result = Compilations.Create()
         .AddSourceText(source)
         .WithReferenceByType<NoPrimitiveAttribute>()
         .AddSourceGenerator(new Generator::Beskar.Memory.Code.NoPrimitiveGenerator.Generator.NoPrimitiveGenerator())
         .Create();

      Assert.Empty(result.Diagnostics);
      Assert.Empty(result.GeneratedDiagnostics);
   }

   [Fact]
   public void MathExtensionsCanBeDisabled()
   {
      var source = """
         using Beskar.Memory.Code.NoPrimitiveGenerator.Attributes;

         namespace TestNamespace;

         [NoPrimitive(GenerateMathExtensions = false)]
         public enum PlainEnum : byte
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

      var generatedTree = result.GeneratedSyntaxTrees.FirstOrDefault(t => t.FilePath.Contains("PlainEnumGenerated"));
      Assert.NotNull(generatedTree);

      var text = generatedTree.ToString();
      Assert.Contains("enum PlainEnumGenerated : byte", text);
      Assert.DoesNotContain("Extensions", text);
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
      Assert.Contains("static partial class MyCustomByteEnumExtensions", text);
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
