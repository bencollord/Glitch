using Glitch.Functional;

namespace Glitch.Functional.Optics;

public readonly record struct Prism<TFocus, TValue>
{
    private readonly Func<TFocus, Option<TValue>> get;
    private readonly Func<TFocus, TValue, TFocus> set;

    public Prism(Func<TFocus, Option<TValue>> get, Func<TFocus, TValue, TFocus> set)
    {
        this.get = get;
        this.set = set;
    }

    public Prism(Func<TFocus, Option<TValue>> get, Func<TFocus, TValue, TValue, TFocus> set)
    {
        this.get = get;
        this.set = (focus, value) => get(focus)
            .Select(old => set(focus, old, value))
            .IfNone(focus);
    }

    /// <summary>
    /// Creates a new prism from the provided get and set functions.
    /// </summary>
    /// <param name="get"></param>
    /// <param name="set"></param>
    /// <returns></returns>
    public static Prism<TFocus, TValue> New(Func<TFocus, Option<TValue>> get, Func<TFocus, TValue, TFocus> set) => new(get, set);

    /// <summary>
    /// Creates a new prism from the provided get and set functions.
    /// The set function takes both the old value and the new value as arguments,
    /// thus allowing things such as replacing an item in an immutable collection.
    /// </summary>
    /// <param name="get"></param>
    /// <param name="set"></param>
    /// <returns></returns>
    public static Prism<TFocus, TValue> New(Func<TFocus, Option<TValue>> get, Func<TFocus, TValue, TValue, TFocus> set)
        => new(get, set);

    public Option<TValue> Get(TFocus focus) => get(focus);

    public TFocus Set(TFocus focus, TValue value) => set(focus, value);

    public Func<TValue, TFocus> Set(TFocus focus)
    {
        var self = this;
        return v => self.Set(focus, v);
    }

    public Func<TFocus, TFocus> Set(TValue value)
    {
        var self = this;
        return f => self.Set(f, value);
    }

    public Func<TFocus, TFocus> Update(Func<TValue, TValue> update)
    {
        var self = this;
        return focus => self.Update(focus, update);
    }

    public TFocus Update(TFocus focus, Func<TValue, TValue> update)
    {
        var self = this;
        return Get(focus).Select(old => self.Set(focus, update(old))).IfNone(focus);
    }

    public Prism<TFocus, TDeeper> Compose<TDeeper>(Func<TValue, TDeeper> get, Func<TValue, TDeeper, TValue> set)
        => Compose(get.Then(Option.Some), set);

    public Prism<TFocus, TDeeper> Compose<TDeeper>(Func<TValue, Option<TDeeper>> get, Func<TValue, TDeeper, TValue> set)
        => Compose(new Prism<TValue, TDeeper>(get, set));

    public Prism<TFocus, TDeeper> Compose<TDeeper>(Lens<TValue, TDeeper> lens)
        => Compose((Prism<TValue, TDeeper>)lens);

    public Prism<TFocus, TDeeper> Compose<TDeeper>(Prism<TValue, TDeeper> next)
    {
        var self = this;
        return new(focus => self.Get(focus).AndThen(next.Get),
                  (focus, deeper) => self.Update(focus, next.Set(deeper)));
    }

    public static implicit operator Prism<TFocus, TValue>(Lens<TFocus, TValue> lens)
        => new(f => Option.Some(lens.Get(f)), lens.Set);

    public static implicit operator Prism<TFocus, TValue>(Lens<TFocus, Option<TValue>> lens)
        => new(lens.Get, (f, v) => lens.Set(f, v));
}
