using System;

namespace Beskar.Memory.Delegates;

/// <summary>
/// Encapsulates a method that has a single ref parameter of a type that may be a ref struct.
/// </summary>
/// <typeparam name="T">The type of the parameter, which may be a ref struct.</typeparam>
/// <param name="value">The reference to the value to pass to the method.</param>
public delegate void RefAction<T>(ref T value)
   where T : allows ref struct;

/// <summary>
/// Encapsulates a method that has a single in ref parameter of a type that may be a ref struct.
/// </summary>
/// <typeparam name="T">The type of the parameter, which may be a ref struct.</typeparam>
/// <param name="value">The read-only reference to the value to pass to the method.</param>
public delegate void InRefAction<T>(in T value)
   where T : allows ref struct;

/// <summary>
/// Encapsulates a method that receives a <see cref="ReadOnlySpan{T}"/> and a state argument that may be a ref struct.
/// </summary>
/// <typeparam name="T">The element type in the span.</typeparam>
/// <typeparam name="TArg">The state argument type, which may be a ref struct.</typeparam>
/// <param name="span">The read-only span.</param>
/// <param name="arg">The state argument.</param>
public delegate void ReadOnlySpanAction<T, in TArg>(ReadOnlySpan<T> span, TArg arg)
   where TArg : allows ref struct;

/// <summary>
/// Encapsulates a method that receives a <see cref="Span{T}"/> and a state argument that may be a ref struct.
/// </summary>
/// <typeparam name="T">The element type in the span.</typeparam>
/// <typeparam name="TArg">The state argument type, which may be a ref struct.</typeparam>
/// <param name="span">The span.</param>
/// <param name="arg">The state argument.</param>
public delegate void SpanAction<T, in TArg>(Span<T> span, TArg arg)
   where TArg : allows ref struct;

/// <summary>
/// Encapsulates a method that receives a <see cref="ReadOnlySpan{T}"/> and a state argument that may be a ref struct and returns a value.
/// </summary>
/// <typeparam name="T">The element type in the span.</typeparam>
/// <typeparam name="TArg">The state argument type, which may be a ref struct.</typeparam>
/// <typeparam name="TResult">The return type, which may be a ref struct.</typeparam>
/// <param name="span">The read-only span.</param>
/// <param name="arg">The state argument.</param>
/// <returns>The result of the function.</returns>
public delegate TResult ReadOnlySpanFunc<T, in TArg, out TResult>(ReadOnlySpan<T> span, TArg arg)
   where TArg : allows ref struct
   where TResult : allows ref struct;
