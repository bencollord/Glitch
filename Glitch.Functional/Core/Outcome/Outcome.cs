namespace Glitch.Functional.Core;

public readonly record struct Mixed<T, E>(T Value, E Error);

public readonly union Outcome<T, E>(Okay<T>, Fail<E>, Mixed<T, E>)
{
    public Outcome<TResult, E> Select<TResult>(Func<T, TResult> map) => BiSelect(map, Identity);

    public Outcome<T, EResult> SelectError<EResult>(Func<E, EResult> map) => BiSelect(Identity, map);

    public Outcome<TResult, EResult> BiSelect<TResult, EResult>(Func<T, TResult> okay, Func<E, EResult> fail) =>
        this switch
        {
            Okay<T>(var val) => new Okay<TResult>(okay(val)),
            Fail<E>(var err) => new Fail<EResult>(fail(err)),
            Mixed<T, E>(var val, var err) => new Mixed<TResult, EResult>(okay(val), fail(err)),
        };

    public TResult Match<TResult>(Func<T, TResult> okay, Func<E, TResult> fail, Func<T, E, TResult> mixed) =>
       this switch
       {
           Okay<T>(var val) => okay(val),
           Fail<E>(var err) => fail(err),
           Mixed<T, E>(var val, var err) => mixed(val, err),
       };

    public TResult Merge<TResult>(Func<T, TResult> okay, Func<E, TResult> fail, Func<TResult, TResult, TResult> merge) =>
        this switch
        {
            Okay<T>(var val) => okay(val),
            Fail<E>(var err) => fail(err),
            Mixed<T, E>(var val, var err) => merge(okay(val), fail(err)),
        };
}