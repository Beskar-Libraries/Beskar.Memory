using Beskar.Memory.Code.Common;
using Beskar.Memory.Code.Models.Diagnostics;
using Beskar.Memory.Code.NoPrimitiveGenerator.Generator.Models;
using Beskar.Memory.Code.NoPrimitiveGenerator.Generator.Rendering;
using Microsoft.CodeAnalysis;

namespace Beskar.Memory.Code.NoPrimitiveGenerator.Generator;

public sealed partial class NoPrimitiveGenerator
{
   private static void Render(
      SourceProductionContext context,
      string assemblyName,
      MaybeSpec<NoPrimitiveSpec> maybeSpec)
   {
      context.DispatchDiagnostics(Diagnostics, maybeSpec);
      if (!maybeSpec.HasValue)
      {
         return;
      }

      var ct = context.CancellationToken;
      ct.ThrowIfCancellationRequested();

      var renderer = new NoPrimitiveEnumRenderer(context)
      {
         Spec = maybeSpec.Value
      };

      var nameSpace = maybeSpec.Value.NamedType.Symbol.NameSpace
         is { Length: > 0 } ns ? ns : "Global.";

      renderer.Render($"{nameSpace}.{maybeSpec.Value.GeneratedEnumName}.g.cs");
   }
}
