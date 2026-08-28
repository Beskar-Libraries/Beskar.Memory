using System.Collections.Immutable;
using Microsoft.CodeAnalysis;

namespace Beskar.Memory.Code.NoPrimitiveGenerator.Generator;

public sealed partial class NoPrimitiveGenerator
{
   private const string AttributeNameSpace = "Beskar.Memory.Code.NoPrimitiveGenerator.Attributes";
   
   private const string NoPrimitiveAttributeName = "NoPrimitiveAttribute";
   private const string NoPrimitiveAttributeFullName = $"{AttributeNameSpace}.{NoPrimitiveAttributeName}";

   private static AttributeData? GetNoPrimitiveAttribute(ImmutableArray<AttributeData> attributes)
   {
      return attributes.FirstOrDefault(IsNoPrimitiveAttribute);
   }
   
   private static bool IsNoPrimitiveAttribute(AttributeData attribute)
   {
      return attribute.AttributeClass?.Name == NoPrimitiveAttributeName 
         && IsRelevantAttribute(attribute);
   }
   
   private static bool IsRelevantAttribute(AttributeData attribute)
   {
      return attribute.AttributeClass is
      {
         ContainingNamespace:
         {
            Name: "Attributes",
            ContainingNamespace:
            {
               Name: "NoPrimitiveGenerator",
               ContainingNamespace:
               {
                  Name: "Code",
                  ContainingNamespace:
                  {
                     Name: "Memory",
                     ContainingNamespace:
                     {
                        Name: "Beskar",
                        ContainingNamespace.IsGlobalNamespace: true
                     }
                  }
               }
            }
         },
      };
   }
}
