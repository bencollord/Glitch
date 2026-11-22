using Glitch.Functional.Errors;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace Glitch.Functional;

/// <summary>
/// Represents a value that may or may not exist and
/// provide monadic operations. Effectively a <see cref="Result{T, E}"/>
/// where the failure case is <see cref="Option.None"/>.
/// </summary>
/// <typeparam name="T"></typeparam>
[Union]
public readonly partial struct Option<T> : Option<T>.IUnionMembers
{
    private readonly Just<T>? value;

    private Option(T value)
    {
        ArgumentNullException.ThrowIfNull(value, nameof(value));
        this.value = value;
    }

    private Option(Nothing? _)
    {
        this.value = default;
    }

    object? IUnionMembers.Value => value.HasValue ? value.Value : Nothing.Value;

    bool IUnionMembers.HasValue => value.HasValue;

    bool IUnionMembers.TryGetValue(out Just<T> value)
    {
        value = this.value.GetValueOrDefault();
        return this.value.HasValue;
    }

    bool IUnionMembers.TryGetValue(out Nothing value)
    {
        if (!this.value.HasValue)
        {
            value = Nothing.Value;
            return true;
        }

        return false;
    }

    public interface IUnionMembers
    {
        static Option<T> Create(Just<T> some) => new(some.Value);
        static Option<T> Create(Nothing _) => new(new Nothing());

        object? Value { get; }
        bool HasValue { get; }

        // Optional but recommended: TryGetValue enables efficient pattern matching
        bool TryGetValue(out Just<T> value);
        bool TryGetValue(out Nothing value);
    }
}
