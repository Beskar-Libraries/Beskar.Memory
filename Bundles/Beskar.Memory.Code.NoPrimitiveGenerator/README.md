# Beskar.Memory.Code.NoPrimitiveGenerator

[![NuGet Version](https://img.shields.io/nuget/v/Beskar.Memory.Code.NoPrimitiveGenerator.svg)](https://www.nuget.org/packages/Beskar.Memory.Code.NoPrimitiveGenerator/)

A high-performance C# incremental source generator that generates enums covering the entire range of their underlying primitive types.

(It is more of a joke than real use)

---

## Core Component Directory

### 1. Attributes & Configuration

* **`NoPrimitiveAttribute`**
   * *Description*: Marks an enum to trigger incremental code generation of an enum populated with all values across the underlying type range.
