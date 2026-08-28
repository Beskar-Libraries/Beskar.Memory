using Beskar.Memory.Code.Common;
using Beskar.Memory.Code.Common.Symbols;
using Beskar.Memory.Code.Diagnostics;
using Beskar.Memory.Code.Models.Diagnostics;
using Beskar.Memory.Code.Models.Symbols;
using Beskar.Memory.Code.Transformers.Archetypes.Options;
using Beskar.Memory.Code.Transformers.Symbols.Options;
using Beskar.Memory.Code.NoPrimitiveGenerator.Generator.Models;
using Microsoft.CodeAnalysis;

namespace Beskar.Memory.Code.NoPrimitiveGenerator.Generator;

public sealed partial class NoPrimitiveGenerator
{
   private static MaybeSpec<NoPrimitiveSpec> Transform(
      GeneratorAttributeSyntaxContext context,
      CancellationToken ct)
   {
      ct.ThrowIfCancellationRequested();

      if (context.TargetSymbol is not INamedTypeSymbol symbol)
      {
         return DiagnosticBuilder<NoPrimitiveSpec>.CreateEmpty();
      }

      using var builder = DiagnosticBuilder<NoPrimitiveSpec>.Create(4);

      if (symbol.TypeKind != TypeKind.Enum)
      {
         return builder.Add(InvalidTargetDiagnosticId).Build();
      }

      var attributes = symbol.GetAttributes();
      if (GetNoPrimitiveAttribute(attributes) is not { } attribute)
      {
         return DiagnosticBuilder<NoPrimitiveSpec>.CreateEmpty();
      }

      ct.ThrowIfCancellationRequested();

      var underlyingType = symbol.EnumUnderlyingType;
      var specialType = underlyingType?.SpecialType ?? SpecialType.System_Int32;

      long min;
      long max;
      bool isSigned;
      string underlyingTypeName;

      switch (specialType)
      {
         case SpecialType.System_Byte:
            min = byte.MinValue;
            max = byte.MaxValue;
            isSigned = false;
            underlyingTypeName = "byte";
            break;

         case SpecialType.System_SByte:
            min = sbyte.MinValue;
            max = sbyte.MaxValue;
            isSigned = true;
            underlyingTypeName = "sbyte";
            break;

         case SpecialType.System_Int16:
            min = short.MinValue;
            max = short.MaxValue;
            isSigned = true;
            underlyingTypeName = "short";
            break;

         case SpecialType.System_UInt16:
            min = ushort.MinValue;
            max = ushort.MaxValue;
            isSigned = false;
            underlyingTypeName = "ushort";
            break;

         default:
            return builder.Add(
               UnsupportedUnderlyingTypeDiagnosticId,
               underlyingType?.ToDisplayString() ?? "unknown").Build();
      }

      string? generatedName = null;
      string? valuePrefix = null;
      var generateMathExtensions = true;

      foreach (var namedArg in attribute.NamedArguments)
      {
         if (namedArg.Key == "GeneratedName" && namedArg.Value.Value is string gName && !string.IsNullOrWhiteSpace(gName))
         {
            generatedName = gName;
         }
         else if (namedArg.Key == "ValuePrefix" && namedArg.Value.Value is string vPrefix && !string.IsNullOrWhiteSpace(vPrefix))
         {
            valuePrefix = vPrefix;
         }
         else if (namedArg.Key == "GenerateMathExtensions" && namedArg.Value.Value is bool gMath)
         {
            generateMathExtensions = gMath;
         }
      }

      generatedName ??= $"{symbol.Name}Generated";
      valuePrefix ??= "Value";

      var namedType = symbol.CreateNamedArchetype(CreateOptions());

      var spec = new NoPrimitiveSpec(
         namedType,
         specialType,
         underlyingTypeName,
         generatedName,
         valuePrefix,
         min,
         max,
         isSigned,
         generateMathExtensions);

      return builder.Build(spec);
   }

   private static ArchetypeTransformOptions CreateOptions()
   {
      return new ArchetypeTransformOptions()
      {
         NamedTypes =
         {
            Depth = 1,
            Load = new NamedTypeSymbolLoadFlags()
         },
         Symbols = new SymbolTransformOptions()
         {
            Load = new SymbolLoadFlags()
         }
      };
   }
}
