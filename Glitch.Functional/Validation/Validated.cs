using Glitch.Functional.Errors;
using System.Collections.Immutable;

namespace Glitch.Functional.Validation;

using static FN;

/// <summary>
/// A validation monad. Equivalent to <see cref="Result{T, E}"/>, but accumulates failures
/// into a <see cref="ImmutableArray{E}"/> instead of short-circuiting on failure.
/// </summary>
/// <typeparam name="T"></typeparam>
/// <typeparam name="E"></typeparam>
public readonly union Validated<T, E>(Okay<T>, Fail<ImmutableArray<E>>) : IResult<T, ImmutableArray<E>>
{
    public readonly bool IsOkay => this is Okay<T>;

    public readonly bool IsFail => this is Fail<ImmutableArray<E>>;

    /// <summary>
    /// Maps the success value if okay.
    /// </summary>
    /// <typeparam name="TResult"></typeparam>
    /// <param name="map"></param>
    /// <returns></returns>
    public Validated<TResult, E> Select<TResult>(Func<T, TResult> map) =>
        this switch
        {
            Okay<T>(var val) => map(val),
            Fail<ImmutableArray<E>> err => err
        };

    /// <summary>
    /// Maps the error values if faulted. The provided function will be applied to each error in the list.
    /// </summary>
    /// <typeparam name="EResult"></typeparam>
    /// <param name="map"></param>
    /// <returns></returns>
    public Validated<T, EResult> SelectError<EResult>(Func<E, EResult> map) =>
        this switch
        {
            Okay<T> ok => ok,
            Fail<ImmutableArray<E>>(var err) => Validated.Fail(err.Select(map)),
        };

    /// <summary>
    /// Maps both the success and error values and returns either/or
    /// wrapped in a new <see cref="Validated{T, E}"/>.
    /// </summary>
    /// <typeparam name="TResult"></typeparam>
    /// <typeparam name="EResult"></typeparam>
    /// <param name="okay"></param>
    /// <param name="fail"></param>
    /// <returns></returns>
    public Validated<TResult, EResult> BiSelect<TResult, EResult>(Func<T, TResult> okay, Func<E, EResult> fail) =>
        this switch
        {
            Okay<T>(var val) => okay(val),
            Fail<ImmutableArray<E>>(var err) => Validated.Fail(err.Select(fail)),
        };

    /// <summary>
    /// Applies a wrapped function to the wrapped value if both are okay.
    /// Otherwise, returns a faulted <see cref="Validated{TResult, E}" />,
    /// containing any errors in either.
    /// </summary>
    /// <typeparam name="TResult"></typeparam>
    /// <param name="function"></param>
    /// <returns></returns>
    public Validated<TResult, E> Apply<TResult>(Validated<Func<T, TResult>, E> function) =>
        Zip(function, (val, fn) => fn(val));

    /// <summary>
    /// Returns other if Okay, otherwise returns a faulted result
    /// containing any errors found in either.
    /// </summary>
    /// <typeparam name="TResult"></typeparam>
    /// <param name="other"></param>
    /// <returns></returns>
    public Validated<TResult, E> And<TResult>(Validated<TResult, E> other) =>
        (this, other) switch
        {
            (Fail<ImmutableArray<E>>(var x), Fail<ImmutableArray<E>>(var y)) => Validated.Fail(x.AddRange(y)),
            (Okay<T>, _) => other,
            (Fail<ImmutableArray<E>> err, _) => err,
        };

    public Validated<TResult, E> And<TResult>(Result<TResult, E> other) => And(Validated.From(other));

    /// <summary>
    /// If Okay, applies the function to the wrapped value. Otherwise, returns
    /// the current error set retyped to <typeparamref name="TResult"/>.
    /// </summary>
    /// 
    /// <remarks>
    /// Since a success value is required to run the <paramref name="bind"/> function,
    /// failed values will not be aggregated, which is important to remember when using
    /// Linq query syntax.
    /// </remarks>
    /// <typeparam name="TResult"></typeparam>
    /// <param name="bind"></param>
    /// <returns></returns>
    public Validated<TResult, E> AndThen<TResult>(Func<T, Validated<TResult, E>> bind) =>
        this switch
        {
            Okay<T>(var val) => bind(val),
            Fail<ImmutableArray<E>> err => err
        };

    /// <summary>
    /// BindMap operation, similar to the two arg overload of SelectMany.
    /// </summary>
    /// <typeparam name="TElement"></typeparam>
    /// <typeparam name="TResult"></typeparam>
    /// <param name="bind"></param>
    /// <param name="project"></param>
    /// <returns></returns>
    public Validated<TResult, E> AndThen<TElement, TResult>(Func<T, Validated<TElement, E>> bind, Func<T, TElement, TResult> project) => AndThen(x => bind(x).Select(y => project(x, y)));

    public Validated<TResult, E> AndThen<TResult>(Func<T, Result<TResult, E>> bind) => AndThen(x => Validated.From(bind(x)));
    public Validated<TResult, E> AndThen<TElement, TResult>(Func<T, Result<TElement, E>> bind, Func<T, TElement, TResult> project) => AndThen(x => Validated.From(bind(x)), project);

    public Validated<TResult, E> SelectMany<TElement, TResult>(Func<T, Validated<TElement, E>> bind, Func<T, TElement, TResult> project) => AndThen(bind, project);
    public Validated<TResult, E> SelectMany<TElement, TResult>(Func<T, Result<TElement, E>> bind, Func<T, TElement, TResult> project) => AndThen(bind, project);

    /// <summary>
    /// If Okay, returns this. If <paramref name="other"/> is Okay, <paramref name="other"/>.
    /// If both fail, returns the combined errors.
    /// </summary>
    /// <param name="other"></param>
    /// <returns></returns>
    public Validated<T, E> Or(Validated<T, E> other) =>
        (this, other) switch
        {
            (Okay<T> ok, _) => ok,
            (_, Okay<T> ok) => ok,
            (Fail<ImmutableArray<E>>(var x), Fail<ImmutableArray<E>>(var y)) => Validated.Fail(x.AddRange(y))
        };

    /// <summary>
    /// Returns the current result if Okay, otherwise applies the provided
    /// function to the current error set and if the result also fails,
    /// returns the combined errors.
    /// </summary>
    /// <param name="other"></param>
    /// <returns></returns>
    public Validated<T, E> OrElse(Func<ImmutableArray<E>, Validated<T, E>> other) =>
        this switch
        {
            Okay<T> ok => ok,
            Fail<ImmutableArray<E>>(var err) => Or(other(err))
        };

    /// <summary>
    /// If Okay, returns <paramref name="okay"/> applied to the wrapped value.
    /// Otherwise, returns <paramref name="fail"/>.
    /// </summary>
    /// <typeparam name="TResult"></typeparam>
    /// <param name="okay"></param>
    /// <param name="fail"></param>
    /// <returns></returns>
    public TResult Match<TResult>(Func<T, TResult> okay, TResult fail) => Match(okay, _ => fail);

    /// <summary>
    /// If Okay, returns <paramref name="okay"/> applied to the wrapped value.
    /// Otherwise, returns <paramref name="fail"/> applied to the wrapped errors.
    /// </summary>
    /// <typeparam name="TResult"></typeparam>
    /// <param name="okay"></param>
    /// <param name="fail"></param>
    /// <returns></returns>
    public TResult Match<TResult>(Func<T, TResult> okay, Func<ImmutableArray<E>, TResult> fail) =>
        this switch
        {
            Okay<T>(var val) => okay(val),
            Fail<ImmutableArray<E>>(var errs) => fail(errs)
        };

    /// <summary>
    /// Unwraps the <typeparamref name="T"/> value, or returns the result of <paramref name="fallback"/>.
    /// </summary>
    /// <param name="fallback"></param>
    /// <returns></returns>
    public T IfFail(Func<ImmutableArray<E>, T> fallback) => Match(Identity, fallback);

    /// <summary>
    /// Unwraps the <typeparamref name="T"/> value, or returns <paramref name="fallback"/>.
    /// </summary>
    /// <param name="fallback"></param>
    /// <returns></returns>
    public T IfFail(T fallback) => Match(Identity, fallback);

    /// <summary>
    /// If Okay, casts the wrapped value to <typeparamref name="TResult"/>,
    /// otherwise returns the current error wrapped in a new result type.
    /// </summary>
    /// <typeparam name="TResult"></typeparam>
    /// <exception cref="InvalidCastException">
    /// If the cast is not valid.
    /// </exception>
    /// <returns></returns>
    public Validated<TResult, E> Cast<TResult>() => Select(DynamicCast<TResult>.From);

    /// <summary>
    /// If Fail, casts the wrapped errors to <typeparamref name="EResult"/>,
    /// otherwise returns the current value wrapped in a new result type.
    /// </summary>
    /// <typeparam name="TResult"></typeparam>
    /// <exception cref="InvalidCastException">
    /// If the cast is not valid.
    /// </exception>
    /// <returns></returns>
    public Validated<T, EResult> CastError<EResult>() => SelectError(DynamicCast<EResult>.From);

    /// <summary>
    /// For a successful result, checks the value against a predicate
    /// and returns the provided <paramref name="error"/> if it fails.
    /// Does nothing for a failed result.
    /// </summary>
    /// <param name="predicate"></param>
    /// <param name="error"></param>
    /// <returns></returns>
    public Validated<T, E> Guard(Func<T, bool> predicate, E error) =>
        this switch
        {
            Okay<T>(var val) when !predicate(val) => error,
            _ => this
        };

    /// <summary>
    /// For a successful validation, checks the value against a predicate
    /// and returns the result of the provided <paramref name="error"/> function
    /// if it fails. Does nothing for a failed validation.
    /// </summary>
    /// <param name="predicate"></param>
    /// <param name="error"></param>
    /// <returns></returns>
    public Validated<T, E> Guard(Func<T, bool> predicate, Func<T, E> error) =>
        this switch
        {
            Okay<T>(var val) when !predicate(val) => error(val),
            _ => this
        };

    /// <summary>
    /// For a successful validation, checks the <paramref name="condition"/>
    /// and returns <paramref name="error"/> if it fails. 
    /// Does nothing for a failed validation.
    /// </summary>
    /// <param name="condition"></param>
    /// <param name="error"></param>
    /// <returns></returns>
    public Validated<T, E> Guard(bool condition, E error)
        => Guard(_ => condition, error);

    /// <summary>
    /// For a successful validation, checks the value against a <paramref name="condition"/>
    /// and returns the result of the provided <paramref name="error"/> function
    /// if it fails. Does nothing for a failed validation.
    /// </summary>
    /// <param name="condition"></param>
    /// <param name="error"></param>
    /// <returns></returns>
    public Validated<T, E> Guard(bool condition, Func<T, E> error)
        => Guard(_ => condition, error);

    /// <summary>
    /// Combines self and <paramref name="other"/> into a validation of a tuple.
    /// If both validations fail, combines the errors.
    /// </summary>
    /// <typeparam name="TOther"></typeparam>
    /// <param name="other"></param>
    /// <returns></returns>
    public Validated<(T, TOther), E> Zip<TOther>(Validated<TOther, E> other)
        => Zip(other, (x, y) => (x, y));

    /// <summary>
    /// Combines two results using a provided function if both are okay.
    /// Otherwise, returns the error value of whichever one failed.
    /// If both failed, combines the errors.
    /// </summary>
    /// <typeparam name="TOther"></typeparam>
    /// <typeparam name="TResult"></typeparam>
    /// <param name="other"></param>
    /// <param name="zipper"></param>
    /// <returns></returns>
    public Validated<TResult, E> Zip<TOther, TResult>(Validated<TOther, E> other, Func<T, TOther, TResult> zipper) =>
        (this, other) switch
        {
            (Okay<T>(var x), Okay<TOther>(var y)) => zipper(x, y),
            (Fail<ImmutableArray<E>>(var x), Fail<ImmutableArray<E>>(var y)) => Validated.Fail(x.AddRange(y)),
            (Fail<ImmutableArray<E>> err, _) => err,
            (_, Fail<ImmutableArray<E>> err) => err,
        };

    /// <summary>
    /// Returns a string representing this <see cref="Validated{T, E}"/>.
    /// If fail, errors are combined into a comma separated list.
    /// </summary>
    /// <returns></returns>
    public override string ToString() =>
        this switch
        {
            Okay<T>(var val) => $"Okay({val})",
            Fail<ImmutableArray<E>>(var err) => $"Error({err.Join(", ")})"
        };

    public T Unwrap() =>
        this switch
        {
            Okay<T>(var val) => val,
            Fail<ImmutableArray<E>>(var errs) => throw new ValidationException(errs.Select(x => Option.Maybe(x!.ToString())).Somes())
        };

    public ImmutableArray<E> UnwrapError() =>
        this switch
        {
            Okay<T>(var val) => Error.BadUnwrap(val).Throw<ImmutableArray<E>>(),
            Fail<ImmutableArray<E>>(var errs) => errs
        };

    public static bool operator true(Validated<T, E> result) => result.IsOkay;

    public static bool operator false(Validated<T, E> result) => result.IsFail;

    public static implicit operator Validated<T, E>(T value) => new Okay<T>(value);

    public static implicit operator Validated<T, E>(E error) => new Fail<ImmutableArray<E>>([error]);

    public static implicit operator Validated<T, E>(Result<T, E> result) => Validated.From(result);
}