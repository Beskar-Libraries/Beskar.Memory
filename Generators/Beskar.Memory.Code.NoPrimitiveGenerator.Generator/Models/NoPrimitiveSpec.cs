using Beskar.Memory.Code.Models.Symbols.Archetypes;
using Microsoft.CodeAnalysis;

namespace Beskar.Memory.Code.NoPrimitiveGenerator.Generator.Models;

public readonly record struct NoPrimitiveSpec(
   NamedTypeSymbolArchetype NamedType,
   SpecialType UnderlyingSpecialType,
   string UnderlyingTypeName,
   string GeneratedEnumName,
   string ValuePrefix,
   long MinValue,
   long MaxValue,
   bool IsSigned,
   bool GenerateMathExtensions);
