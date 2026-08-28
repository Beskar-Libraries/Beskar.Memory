namespace Beskar.Memory.Code.NoPrimitiveGenerator.Attributes;

/// <summary>
/// Marks an enum to generate a companion enum containing all possible values for its underlying primitive type, along with optional math extensions.
/// </summary>
[AttributeUsage(AttributeTargets.Enum, Inherited = false, AllowMultiple = false)]
public sealed class NoPrimitiveAttribute : Attribute
{
   /// <summary>
   /// Gets or sets the custom name of the generated enum. If <see langword="null"/>, defaults to '{TargetEnumName}Generated'.
   /// </summary>
   public string? GeneratedName { get; set; }

   /// <summary>
   /// Gets or sets the prefix for each value member. If <see langword="null"/>, defaults to 'Value'.
   /// </summary>
   public string? ValuePrefix { get; set; }

   /// <summary>
   /// Gets or sets a value indicating whether math extension methods should be generated for the enum. Defaults to <see langword="true"/>.
   /// </summary>
   public bool GenerateMathExtensions { get; set; } = true;
}
