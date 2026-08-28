using Microsoft.CodeAnalysis;

namespace Beskar.Memory.Code.NoPrimitiveGenerator.Generator;

public sealed partial class NoPrimitiveGenerator
{
   public static string InvalidTargetDiagnosticId => InvalidTargetRule.Id;
   public static readonly DiagnosticDescriptor InvalidTargetRule = new(
      id: "NP001",
      title: "Invalid [NoPrimitive] usage",
      messageFormat: "Invalid target for being decorated with [NoPrimitive]. Target must be an enum.",
      category: "NoPrimitiveGenerator",
      defaultSeverity: DiagnosticSeverity.Error,
      isEnabledByDefault: true);

   public static string UnsupportedUnderlyingTypeDiagnosticId => UnsupportedUnderlyingTypeRule.Id;
   public static readonly DiagnosticDescriptor UnsupportedUnderlyingTypeRule = new(
      id: "NP002",
      title: "Unsupported enum underlying type for [NoPrimitive]",
      messageFormat: "The underlying type '{0}' is not supported for full-range enum generation because its range is too large",
      category: "NoPrimitiveGenerator",
      defaultSeverity: DiagnosticSeverity.Error,
      isEnabledByDefault: true);

   private static readonly Dictionary<string, DiagnosticDescriptor> Diagnostics = new()
   {
      [InvalidTargetDiagnosticId] = InvalidTargetRule,
      [UnsupportedUnderlyingTypeDiagnosticId] = UnsupportedUnderlyingTypeRule
   };
}
